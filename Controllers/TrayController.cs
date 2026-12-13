using System.Diagnostics;
using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;

namespace PinoDesktop.Controllers;

public sealed class TrayController : IDisposable
{
    private readonly Window _window;
    private readonly Forms.NotifyIcon _notifyIcon;
    private readonly Forms.ContextMenuStrip _menu;
    private readonly Forms.ToolStripMenuItem _visibilityItem;
    private readonly Forms.ToolStripMenuItem _topmostItem;
    private readonly Icon _trayIcon;

    private bool _disposed;

    public TrayController(Window window)
    {
        _window = window;
        _visibilityItem = new Forms.ToolStripMenuItem("Hide Pino");
        _visibilityItem.Click += (_, _) => ToggleVisibility();
        _topmostItem = new Forms.ToolStripMenuItem("Always on top")
        {
            Checked = _window.Topmost
        };

        _topmostItem.Click += (_, _) =>
        {
            _window.Topmost = !_window.Topmost;
            _topmostItem.Checked = _window.Topmost;
        };

        _menu = new Forms.ContextMenuStrip();

        _menu.Items.Add(_visibilityItem);
        _menu.Items.Add(_topmostItem);
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add("Visit pinos.world", null, (_, _) => OpenWebsite());
        _menu.Items.Add("About Pino", null, (_, _) => ShowAbout());
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add("Exit", null, (_, _) => Application.Current.Shutdown());

        var iconUri = new Uri("pack://application:,,,/Assets/Branding/Pino.ico", UriKind.Absolute);

        using var iconStream = Application.GetResourceStream(iconUri)?.Stream
            ?? throw new InvalidOperationException("Pino icon resource not found.");

        _trayIcon = new Icon(iconStream);

        _notifyIcon = new Forms.NotifyIcon
        {
            Text = "Pino",
            Icon = _trayIcon,
            ContextMenuStrip = _menu,
            Visible = true
        };

        _notifyIcon.DoubleClick += (_, _) => ToggleVisibility();
    }

    private void ToggleVisibility()
    {
        if (_window.IsVisible)
        {
            _window.Hide();
            _visibilityItem.Text = "Show Pino";
        }
        else
        {
            _window.Show();
            _visibilityItem.Text = "Hide Pino";
        }
    }

    private static void OpenWebsite()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://pinos.world",
            UseShellExecute = true
        });
    }

    private static void ShowAbout()
    {
        MessageBox.Show(
            "Pino\n" +
            "A little life alongside yours.\n\n" +
            "An unofficial desktop companion for Pino.\n" +
            "Inspired by pinos.world.",
            "About Pino",
            MessageBoxButton.OK,
            MessageBoxImage.Information
        );
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _menu.Dispose();
        _trayIcon.Dispose();
    }
}
