using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PinoDesktop.Controllers;
using PinoDesktop.Models;
using PinoDesktop.Services;

namespace PinoDesktop;

public partial class MainWindow : Window
{
    private readonly AnimationController _animationController;
    private readonly MovementController _movementController;
    private readonly TrayController _trayController;
    private CancellationTokenSource? _pollCancellation;

    public MainWindow()
    {
        InitializeComponent();

        _animationController = new AnimationController(CompanionImage);
        _movementController = new MovementController(this, CompanionImage, _animationController);
        _trayController = new TrayController(this);
    }

    private async void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        if (_pollCancellation is not null)
        {
            return;
        }

        var workArea = SystemParameters.WorkArea;

        Left = workArea.Right - Width - 24;
        Top = workArea.Bottom - Height - 24;

        _animationController.Play("Idle1");

        CompanionImage.ToolTip = "Connecting to Pino's world...";

        using var cancellation = new CancellationTokenSource();

        _pollCancellation = cancellation;

        try
        {
            await PollPinoAsync(cancellation.Token);
        }
        catch (OperationCanceledException)
            when (cancellation.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        finally
        {
            _pollCancellation = null;
        }
    }

    private async Task PollPinoAsync(
        CancellationToken cancellationToken)
    {
        using var api = new PinoApiService();

        while (!cancellationToken.IsCancellationRequested)
        {
            var delay = PinoApiService.RefreshInterval;

            PinoState? state = null;

            try
            {
                state = await api.GetStateAsync(
                    cancellationToken
                );
            }
            catch (Exception exception) when (
                exception is HttpRequestException or
                JsonException or
                OperationCanceledException)
            {
                cancellationToken.ThrowIfCancellationRequested();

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

                CompanionImage.ToolTip = "Connection unavailable.\n" + "Retaining last known animation.";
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
            $"{state.World.Name} | {state.World.Time}\n\n" +
            $"Activity: {state.Doing ?? "Unknown"}\n" +
            $"Mood: {state.Feeling.Mood:P0}\n" +
            $"Energy: {state.Feeling.Energy:P0}\n\n" +
            $"Reported at: {state.At.ToLocalTime():HH:mm:ss}";
    }



    private void Animation_Click(
        object sender,
        RoutedEventArgs e)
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

    private void Exit_Click(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.Shutdown();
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
