using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PinoDesktop.Controllers;
using PinoDesktop.Models;
using PinoDesktop.Services;
using System.Windows.Threading;
using System.ComponentModel;
using System.Windows.Media;

namespace PinoDesktop;

public partial class MainWindow : Window
{
    private readonly AnimationController _animationController;
    private readonly MovementController _movementController;
    private readonly TrayController _trayController;
    private readonly AppSettings _settings = SettingsService.Load();
    private CancellationTokenSource? _pollCancellation;

    private const double BaseWidth = 320;
    private const double BaseHeight = 350;

    private int _sizePercent = 100;

    public MainWindow()
    {
        InitializeComponent();

        SetCompanionSize(_settings.SizePercent);

        Topmost = _settings.AlwaysOnTop;

        ThoughtBubble.Visibility = _settings.ShowThoughtBubbles ? Visibility.Visible : Visibility.Collapsed;

        _animationController = new AnimationController(CompanionImage);

        _movementController = new MovementController(this, CompanionImage, _animationController)
        {
            IsEnabled = _settings.AutonomousMovement
        };

        _trayController = new TrayController(
            this,
            _movementController,
            ThoughtBubble,
            SaveSettings,
            _sizePercent,
            SetCompanionSize
        );
    }

    private void SetCompanionSize(int sizePercent)
    {
        _sizePercent = sizePercent is 75 or 100 or 125 or 150 ? sizePercent : 100;

        var screen = IsLoaded ? DesktopGeometry.GetScreen(this) : null;

        double scale = _sizePercent / 100.0;

        CompanionLayout.LayoutTransform = new ScaleTransform(scale, scale);

        Width = BaseWidth * scale;
        Height = BaseHeight * scale;

        if (screen is not null)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                if (IsLoaded && DesktopGeometry.TryGetBounds(this, out var bounds))
                {
                    DesktopGeometry.TryMoveWithin(this, screen.WorkingArea, bounds.Left, bounds.Top);

                    SaveSettings();
                }
            }));
        }
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_pollCancellation is not null)
        {
            return;
        }

        RestoreWindowPosition();

        _animationController.Play("Idle1");

        CompanionImage.ToolTip = "Connecting to Pino's world...";

        using var cancellation = new CancellationTokenSource();

        _pollCancellation = cancellation;

        try
        {
            await PollPinoAsync(cancellation.Token);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        finally
        {
            _pollCancellation = null;
        }
    }

    private void RestoreWindowPosition()
    {
        if (_settings.ScreenLeft is int x && _settings.ScreenTop is int y)
        {
            var screen = DesktopGeometry.GetScreen(x, y);

            DesktopGeometry.TryMoveWithin(this, screen.WorkingArea, x, y);

            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                if (IsLoaded && IsVisible)
                {
                    DesktopGeometry.TryMoveWithin(this, screen.WorkingArea, x, y);
                }
            }));

            return;
        }

        var workArea = SystemParameters.WorkArea;

        double maximumLeft = Math.Max(workArea.Left, workArea.Right - Width);
        double maximumTop = Math.Max(workArea.Top, workArea.Bottom - Height);

        double left = _settings.WindowLeft ?? maximumLeft - 24;
        double top = _settings.WindowTop ?? maximumTop - 24;

        if (!double.IsFinite(left))
        {
            left = maximumLeft - 24;
        }

        if (!double.IsFinite(top))
        {
            top = maximumTop - 24;
        }

        Left = Math.Clamp(left, workArea.Left, maximumLeft);
        Top = Math.Clamp(top, workArea.Top, maximumTop);
    }

    private void SaveSettings()
    {
        bool hasBounds = DesktopGeometry.TryGetBounds(this, out var bounds);

        var settings = new AppSettings
        {
            SizePercent = _sizePercent,
            ScreenLeft = hasBounds ? bounds.Left : _settings.ScreenLeft,
            ScreenTop = hasBounds ? bounds.Top : _settings.ScreenTop,
            AlwaysOnTop = Topmost,
            AutonomousMovement = _movementController.IsEnabled,
            ShowThoughtBubbles = ThoughtBubble.Visibility == Visibility.Visible
        };

        SettingsService.Save(settings);
    }

    private async Task PollPinoAsync(CancellationToken cancellationToken)
    {
        using var api = new PinoApiService();

        while (!cancellationToken.IsCancellationRequested)
        {
            var delay = PinoApiService.RefreshInterval;

            PinoState? state = null;
            string? failureDetails = null;

            try
            {
                state = await api.GetStateAsync(cancellationToken);
            }
            catch (Exception exception) when (
                exception is HttpRequestException or
                JsonException or
                OperationCanceledException)
            {
                cancellationToken.ThrowIfCancellationRequested();

                System.Diagnostics.Debug.WriteLine($"Pino API error: {exception}");
                failureDetails = exception.Message;

                delay = PinoApiService.RetryInterval;
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (state is not null)
            {
                ApplyPinoState(state);
            }
            else
            {
                BubbleActivity.Text = "Pino's world is temporarily unavailable.";

                BubbleThought.Text = string.Empty;
                BubbleThought.Visibility = Visibility.Collapsed;

                CompanionImage.ToolTip = failureDetails ?? "Unknown connection error.";
            }

            await Task.Delay(delay, cancellationToken);
        }
    }

    private void ApplyPinoState(PinoState state)
    {
        var animation = PinoBehaviourController.SelectAnimation(state);

        _animationController.Play(animation);

        BubbleActivity.Text = state.Asleep ? "Sleeping" : string.IsNullOrWhiteSpace(state.Doing) ? "Activity unavailable" : state.Doing;

        bool hasThought = !string.IsNullOrWhiteSpace(state.Thought);

        BubbleThought.Text = hasThought ? $"“{state.Thought}”" : string.Empty;
        BubbleThought.Visibility = hasThought ? Visibility.Visible : Visibility.Collapsed;

        CompanionImage.ToolTip =
            $"{state.Name}\n" +
            $"{state.World.Name} | {state.World.Time ?? "Time unavailable"}\n\n" +
            $"Activity: {state.Doing ?? "Unknown"}\n" +
            $"Mood: {state.Feeling.Mood:P0}\n" +
            $"Energy: {state.Feeling.Energy:P0}\n\n" +
            $"Reported at: {state.At.ToLocalTime():HH:mm:ss}";
    }

    private void Animation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not MenuItem item ||
            item.Tag is not string animationName)
        {
            return;
        }

        switch (animationName)
        {
            case "StandToSit":
                _animationController.Play("Sit");
                break;

            case "SitToStand":
                _animationController.Play("Idle1");
                break;

            default:
                _animationController.Play(animationName);
                break;
        }
    }

    private void Companion_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        _movementController.Pause();

        try
        {
            DragMove();
        }
        finally
        {
            _movementController.Resume();
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);

        if (!e.Cancel)
        {
            SaveSettings();
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _pollCancellation?.Cancel();

        _trayController.Dispose();
        _movementController.Dispose();
        _animationController.Dispose();

        base.OnClosed(e);
    }
}
