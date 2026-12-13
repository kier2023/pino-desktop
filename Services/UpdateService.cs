using Velopack;
using Velopack.Sources;

namespace PinoDesktop.Services;

public sealed class UpdateService
{
    private const string RepositoryUrl = "https://github.com/kier2023/pino-desktop";

    public static readonly TimeSpan CheckInterval = TimeSpan.FromHours(6);

    private readonly UpdateManager _manager;

    public bool IsInstalled => _manager.IsInstalled;

    public string? CurrentVersion => _manager.CurrentVersion?.ToString();

    public UpdateService()
    {
        var source = new GithubSource(RepositoryUrl, null, false);

        _manager = new UpdateManager(source);
    }

    public UpdateService(string localReleaseDirectory)
    {
        _manager = new UpdateManager(localReleaseDirectory);
    }

    public async Task<UpdateInfo?> CheckForUpdatesAsync()
    {
        if (!IsInstalled)
        {
            return null;
        }

        return await _manager.CheckForUpdatesAsync();
    }

    public async Task DownloadUpdateAsync(
        UpdateInfo update,
        Action<int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        await _manager.DownloadUpdatesAsync(update, progress, cancellationToken);
    }

    public void PrepareRestart(UpdateInfo update)
    {
        _manager.WaitExitThenApplyUpdates(
            update.TargetFullRelease,
            silent: false,
            restart: true
        );
    }
}
