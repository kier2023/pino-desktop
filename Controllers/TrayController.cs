using System.Diagnostics;
using System.Drawing;
using System.Windows;
using Forms = System.Windows.Forms;
using PinoDesktop.Services;
using PinoDesktop.Views;

namespace PinoDesktop.Controllers;

public sealed class TrayController : IDisposable
{
    private readonly Window _window;
    private readonly Forms.NotifyIcon _notifyIcon;
    private readonly Forms.ContextMenuStrip _menu;
    private readonly Forms.ToolStripMenuItem _visibilityItem;
    private readonly Icon _trayIcon;
    private readonly UpdateController _updateController;

    private bool _disposed;

    public TrayController(
        Window window,
        MovementController movementController,
        FrameworkElement thoughtBubble,
        Action saveSettings,
        int sizePercent,
        Action<int> setCompanionSize)
    {
        _window = window;
        _updateController = new UpdateController(new UpdateService());
        _visibilityItem = new Forms.ToolStripMenuItem("Hide Pino");
        _visibilityItem.Click += (_, _) => ToggleVisibility();

        _menu = new Forms.ContextMenuStrip();

        _menu.Items.Add(_visibilityItem);
        _menu.Items.Add(new Forms.ToolStripSeparator());

        _menu.Items.Add(CreateToggle(
            "Always on top",
            _window.Topmost,
            enabled => _window.Topmost = enabled,
            saveSettings
        ));

        _menu.Items.Add(CreateToggle(
            "Autonomous movement",
            movementController.IsEnabled,
            enabled => movementController.IsEnabled = enabled,
            saveSettings
        ));

        _menu.Items.Add(CreateToggle(
            "Show thought bubbles",
            thoughtBubble.Visibility == Visibility.Visible,
            enabled => thoughtBubble.Visibility = enabled
                ? Visibility.Visible
                : Visibility.Collapsed,
            saveSettings
        ));

        _menu.Items.Add(CreateSizeMenu(sizePercent, setCompanionSize));
        _menu.Items.Add(CreateStartupToggle());
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add("Visit pinos.world", null, (_, _) => OpenWebsite());

        var updateItem = new Forms.ToolStripMenuItem("Check for updates");

        updateItem.Click += async (_, _) => await _updateController.CheckAsync(true);

        _updateController.StatusChanged += status => updateItem.Text = status;

        _menu.Items.Add(updateItem);

        _menu.Items.Add("About Pino", null, (_, _) => ShowAbout());
        _menu.Items.Add(new Forms.ToolStripSeparator());
        _menu.Items.Add("Exit", null, (_, _) => Application.Current.Shutdown());

        var iconUri = new Uri("pack://application:,,,/Assets/Branding/Pino.ico", UriKind.Absolute);

        using var iconStream = Application.GetResourceStream(iconUri)?.Stream ?? throw new InvalidOperationException("Pino icon resource not found.");

        using var icon = new Icon(iconStream);

        _trayIcon = (Icon)icon.Clone();

        _notifyIcon = new Forms.NotifyIcon
        {
            Text = "Pino",
            Icon = _trayIcon,
            ContextMenuStrip = _menu,
            Visible = true
        };

        _notifyIcon.DoubleClick += (_, _) => ToggleVisibility();
    }

    public void StartUpdateChecks()
    {
        _updateController.Start();
    }

    private static Forms.ToolStripMenuItem CreateToggle(
        string title,
        bool initialValue,
        Action<bool> apply,
        Action saveSettings)
    {
        var item = new Forms.ToolStripMenuItem(title)
        {
            Checked = initialValue,
            CheckOnClick = true
        };

        item.Click += (_, _) =>
        {
            apply(item.Checked);
            saveSettings();
        };

        return item;
    }

    private static Forms.ToolStripMenuItem CreateSizeMenu(int selectedSize, Action<int> apply)
    {
        var menu = new Forms.ToolStripMenuItem("Companion size");

        var sizes = new Dictionary<int, string>
        {
            [75] = "Small (75%)",
            [100] = "Normal (100%)",
            [125] = "Large (125%)",
            [150] = "Extra large (150%)"
        };

        foreach (var size in sizes)
        {
            var item = new Forms.ToolStripMenuItem(size.Value)
            {
                Checked = size.Key == selectedSize
            };

            item.Click += (_, _) =>
            {
                foreach (Forms.ToolStripMenuItem option in menu.DropDownItems)
                {
                    option.Checked = false;
                }

                item.Checked = true;

                apply(size.Key);
            };

            menu.DropDownItems.Add(item);
        }

        return menu;
    }

    private static Forms.ToolStripMenuItem CreateStartupToggle()
    {
        var item = new Forms.ToolStripMenuItem("Start with Windows")
        {
            Checked = StartupService.IsEnabled(),
            CheckOnClick = false
        };

        item.Click += (_, _) =>
        {
            bool enabled = !item.Checked;

            if (StartupService.SetEnabled(enabled))
            {
                item.Checked = enabled;
                return;
            }

            MessageBox.Show(
                "Unable to update the Windows startup preference.",
                "Pino",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
        };

        return item;
    }

    public void ToggleVisibility()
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

    public static void OpenWebsite()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://pinos.world",
            UseShellExecute = true
        });
    }

    public static void ShowAbout()
    {
        var window = new AboutWindow();

        window.ShowDialog();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _updateController.Dispose();
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _menu.Dispose();
        _trayIcon.Dispose();
    }
}
