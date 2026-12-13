using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using PinoDesktop.Services;

namespace PinoDesktop.Controllers;

public sealed class MovementController : IDisposable
{
    private const double MovementSpeed = 65.0;

    private readonly Window _window;
    private readonly Image _image;
    private readonly AnimationController _animationController;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly ScaleTransform _direction = new(1, 1);

    private int? _targetX;
    private string? _monitorName;
    private bool _isPaused;

    public bool IsEnabled { get; set; } = true;

    public MovementController(Window window, Image image, AnimationController animationController)
    {
        _window = window;
        _image = image;
        _animationController = animationController;

        _image.RenderTransformOrigin = new Point(0.5, 0.5);
        _image.RenderTransform = _direction;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(33)
        };

        _timer.Tick += MovementTick;
        _timer.Start();
    }

    private void MovementTick(object? sender, EventArgs e)
    {
        double elapsed = Math.Min(_clock.Elapsed.TotalSeconds, 0.1);

        _clock.Restart();

        if (!_window.IsLoaded ||
            !_window.IsVisible ||
            !IsEnabled ||
            _isPaused ||
            _image.ContextMenu?.IsOpen == true ||
            _animationController.CurrentAnimation != "BirdWalk")
        {
            _targetX = null;
            return;
        }

        if (!DesktopGeometry.TryGetBounds(_window, out var bounds))
        {
            return;
        }

        var screen = DesktopGeometry.GetScreen(_window);
        var workArea = screen.WorkingArea;

        if (_monitorName != screen.DeviceName)
        {
            _monitorName = screen.DeviceName;
            _targetX = null;
        }

        int minimumX = workArea.Left;
        int maximumX = workArea.Right - bounds.Width;
        int maximumY = workArea.Bottom - bounds.Height;

        if (maximumX <= minimumX || maximumY < workArea.Top)
        {
            _targetX = null;
            return;
        }

        int currentX = Math.Clamp(bounds.Left, minimumX, maximumX);
        int currentY = Math.Clamp(bounds.Top, workArea.Top, maximumY);

        _targetX ??= Random.Shared.Next(minimumX, maximumX + 1);
        _targetX = Math.Clamp(_targetX.Value, minimumX, maximumX);

        int distance = _targetX.Value - currentX;

        if (distance == 0)
        {
            _targetX = null;

            DesktopGeometry.TryMove(_window, currentX, currentY);
            return;
        }

        double dpiScale = VisualTreeHelper.GetDpi(_window).DpiScaleX;
        double speed = MovementSpeed * dpiScale;
        int direction = Math.Sign(distance);

        int movement = (int)Math.Round(
            Math.Min(Math.Abs(distance), speed * elapsed)
        );

        _direction.ScaleX = direction;

        int nextX = Math.Clamp(
            currentX + movement * direction,
            minimumX,
            maximumX
        );

        DesktopGeometry.TryMove(_window, nextX, currentY);
    }

    public void Pause()
    {
        _isPaused = true;
        _targetX = null;
    }

    public void Resume()
    {
        _isPaused = false;
        _clock.Restart();
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= MovementTick;
        _clock.Stop();
    }
}
