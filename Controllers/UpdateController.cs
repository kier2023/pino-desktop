using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using PinoDesktop.Services;

namespace PinoDesktop.Controllers;

public sealed class UpdateController : IDisposable
{
    private readonly UpdateService _service;
    private readonly DispatcherTimer _timer;

    private CancellationTokenSource? _operation;
    private bool _disposed;
    private bool _started;

    public event Action<string>? StatusChanged;

    public UpdateController(UpdateService service)
    {
        _service = service;

        _timer = new DispatcherTimer
        {
            Interval = UpdateService.CheckInterval
        };

        _timer.Tick += TimerTick;
    }

    public void Start()
    {
        if (_started || _disposed)
        {
            return;
        }

        _started = true;

        _timer.Start();

        _ = CheckAsync(false);
    }

    private async void TimerTick(object? sender, EventArgs e)
    {
        await CheckAsync(false);
    }

    public async Task CheckAsync(bool manual)
    {
        if (_disposed || _operation is not null)
        {
            return;
        }

        using var cancellation = new CancellationTokenSource();

        _operation = cancellation;

        bool approved = false;

        try
        {
            if (!_service.IsInstalled)
            {
                if (manual)
                {
                    MessageBox.Show(
                        "Automatic updates are available in the installed version of Pino.",
                        "Pino updates",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }

                return;
            }

            StatusChanged?.Invoke("Checking for updates...");

            var update = await _service.CheckForUpdatesAsync();

            cancellation.Token.ThrowIfCancellationRequested();

            if (update is null)
            {
                if (manual)
                {
                    MessageBox.Show(
                        "You're running the latest version of Pino.",
                        "Pino updates",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }

                return;
            }

            string version = update.TargetFullRelease.Version.ToString();
            string notes = update.TargetFullRelease.NotesMarkdown ?? string.Empty;

            if (notes.Length > 1200)
            {
                notes = notes[..1200] + "...";
            }

            string message = $"Pino {version} is available.\n\n";

            if (!string.IsNullOrWhiteSpace(notes))
            {
                message += $"What's new:\n{notes}\n\n";
            }

            message += "Would you like to download and install this update?";

            approved = MessageBox.Show(
                message,
                "A little update for Pino!",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            ) == MessageBoxResult.Yes;

            cancellation.Token.ThrowIfCancellationRequested();

            if (!approved)
            {
                return;
            }

            StatusChanged?.Invoke("Downloading update...");

            IProgress<int> progress = new Progress<int>(percent =>
            {
                if (!_disposed && _operation == cancellation)
                {
                    StatusChanged?.Invoke($"Downloading update ({percent}%)");
                }
            });

            await _service.DownloadUpdateAsync(update, progress.Report, cancellation.Token);

            cancellation.Token.ThrowIfCancellationRequested();

            StatusChanged?.Invoke("Installing update...");

            _service.PrepareRestart(update);

            Application.Current.Shutdown();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            // Application shutdown.
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"Update error: {exception}");

            if (!_disposed && (manual || approved))
            {
                MessageBox.Show(
                    $"Unable to update Pino.\n\n{exception.Message}",
                    "Pino updates",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }
        }
        finally
        {
            _operation = null;

            if (!_disposed)
            {
                StatusChanged?.Invoke("Check for updates");
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _timer.Stop();
        _timer.Tick -= TimerTick;

        _operation?.Cancel();
    }
}
