using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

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
    private double? _targetX;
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

        if (!_window.IsVisible || !_window.IsLoaded || !IsEnabled || _isPaused || _image.ContextMenu?.IsOpen == true || _animationController.CurrentAnimation != "BirdWalk")
        {
            _targetX = null;
            return;
        }

        var workArea = SystemParameters.WorkArea;

        double minimumX = workArea.Left;
        double maximumX = workArea.Right - _window.ActualWidth;

        if (maximumX <= minimumX || _window.Left < minimumX || _window.Left > maximumX || _window.Top < workArea.Top || _window.Top + _window.ActualHeight > workArea.Bottom)
        {
            _targetX = null;
            return;
        }

        _targetX ??= minimumX + Random.Shared.NextDouble() * (maximumX - minimumX);

        double distance = _targetX.Value - _window.Left;

        if (Math.Abs(distance) < 1.0)
        {
            _targetX = null;
            return;
        }

        double direction = Math.Sign(distance);
        double movement = Math.Min(Math.Abs(distance), MovementSpeed * elapsed);

        _direction.ScaleX = direction;

        _window.Left = Math.Clamp(
            _window.Left + movement * direction,
            minimumX,
            maximumX
        );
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
