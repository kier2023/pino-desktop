using System.Threading;
using System.Windows;
using Velopack;

namespace PinoDesktop;

public partial class App : Application
{
    private Mutex? _instanceMutex;
    private bool _ownsMutex;

    [STAThread]
    private static void Main()
    {
        VelopackApp.Build()
            .SetAutoApplyOnStartup(false)
            .Run();

        var app = new App();

        app.InitializeComponent();
        app.Run();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        _instanceMutex = new Mutex(
            true,
            @"Local\PinoDesktop.SingleInstance",
            out bool createdNew
        );

        _ownsMutex = createdNew;

        if (!_ownsMutex)
        {
            MessageBox.Show(
                "Pino is already running. Look for him in your system tray.",
                "Pino",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            Shutdown();
            return;
        }

        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_ownsMutex)
        {
            _instanceMutex?.ReleaseMutex();
        }

        _instanceMutex?.Dispose();

        base.OnExit(e);
    }
}
