using System.Diagnostics;
using System.Reflection;
using System.Windows;

namespace PinoDesktop.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();

        var version = typeof(AboutWindow).Assembly.GetName().Version;

        VersionText.Text = version is not null ? $"Version {version.ToString(3)}" : "Version unavailable";
    }

    private void Website_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://pinos.world",
            UseShellExecute = true
        });
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
