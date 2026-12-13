
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace PinoDesktop.Controllers;

public sealed class AnimationController : IDisposable
{
    private static readonly Dictionary<string, (
        int FirstFrame,
        int FrameCount,
        int FrameStep,
        string Prefix
    )> Animations = new()
    {
        ["Idle1"] = (1, 15, 2, "idle_"),
        ["BirdWalk"] = (0, 11, 2, "frame_"),
        ["Eat1"] = (1, 45, 2, "frame_"),
        ["Inspect"] = (1, 61, 2, "frame_"),
        ["Rummage"] = (1, 63, 2, "frame_"),
        ["Sit"] = (1, 60, 2, "frame_"),
        ["SitToStand"] = (1, 42, 1, "frame_"),
        ["Sleep"] = (1, 42, 2, "frame_"),
        ["StandToSit"] = (1, 42, 1, "frame_"),
        ["Watch"] = (1, 60, 2, "frame_")
    };

    private static readonly HashSet<string> SeatedAnimations = new()
    {
        "Sit"
    };

    private static readonly HashSet<string> TransitionAnimations = new()
    {
        "StandToSit",
        "SitToStand"
    };

    private readonly Image _image;
    private readonly DispatcherTimer _timer;

    private List<BitmapImage> _frames = new();

    private int _currentFrame;
    private string? _currentAnimation;
    private string _requestedAnimation = "Idle1";

    private bool _isSeated;
    private bool _disposed;

    public string? CurrentAnimation => _currentAnimation;
    public string RequestedAnimation => _requestedAnimation;
    public bool IsSeated => _isSeated;

    public bool IsTransitioning =>
        _currentAnimation is not null &&
        TransitionAnimations.Contains(_currentAnimation);

    public AnimationController(Image image)
    {
        _image = image;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1.0 / 12.0)
        };

        _timer.Tick += AnimationTick;
    }

    public void Play(
        string animationName,
        string? nextAnimation = null)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        animationName = (animationName, nextAnimation) switch
        {
            ("StandToSit", null or "Sit") => "Sit",
            ("SitToStand", null or "Idle1") => "Idle1",
            (_, null) => animationName,

            _ => throw new ArgumentException(
                "Unsupported animation sequence."
            )
        };

        if (!Animations.ContainsKey(animationName))
        {
            throw new ArgumentException(
                $"Unknown animation: {animationName}"
            );
        }

        if (TransitionAnimations.Contains(animationName))
        {
            throw new ArgumentException(
                "Transition animations are managed automatically."
            );
        }

        _requestedAnimation = animationName;

        if (_currentAnimation is null)
        {
            StartAnimation(ResolveNextAnimation());
        }
    }

    private string ResolveNextAnimation()
    {
        bool requiresSeatedPosture =
            SeatedAnimations.Contains(_requestedAnimation);

        if (_isSeated && !requiresSeatedPosture)
        {
            return "SitToStand";
        }

        if (!_isSeated && requiresSeatedPosture)
        {
            return "StandToSit";
        }

        return _requestedAnimation;
    }

    private void StartAnimation(string animationName)
    {
        var animation = Animations[animationName];
        var frames = LoadFrames(animationName);

        _timer.Stop();

        _frames = frames;
        _currentAnimation = animationName;
        _currentFrame = 0;

        _image.Source = _frames[0];

        double playbackFps = 24.0 / animation.FrameStep;

        _timer.Interval =
            TimeSpan.FromSeconds(1.0 / playbackFps);

        _timer.Start();
    }

    private static List<BitmapImage> LoadFrames(
        string animationName)
    {
        var animation = Animations[animationName];
        var frames = new List<BitmapImage>();

        for (int i = 0; i < animation.FrameCount; i++)
        {
            int frameNumber =
                animation.FirstFrame +
                (i * animation.FrameStep);

            var uri = new Uri(
                $"pack://application:,,,/Assets/Sprites/" +
                $"{animationName}/" +
                $"{animation.Prefix}{frameNumber:D4}.png",
                UriKind.Absolute
            );

            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.UriSource = uri;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            frames.Add(bitmap);
        }

        return frames;
    }

    private void AnimationTick(object? sender, EventArgs e)
    {
        if (_frames.Count == 0)
        {
            return;
        }

        _currentFrame++;

        if (_currentFrame < _frames.Count)
        {
            _image.Source = _frames[_currentFrame];
            return;
        }

        CompleteAnimation();
    }

    private void CompleteAnimation()
    {
        switch (_currentAnimation)
        {
            case "StandToSit":
                _isSeated = true;
                break;

            case "SitToStand":
                _isSeated = false;
                break;
        }

        string nextAnimation = ResolveNextAnimation();

        if (nextAnimation != _currentAnimation)
        {
            StartAnimation(nextAnimation);
            return;
        }

        _currentFrame = 0;
        _image.Source = _frames[0];
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _timer.Stop();
        _timer.Tick -= AnimationTick;

        _image.Source = null;
        _frames.Clear();
    }
}
