using System.Diagnostics;
using System.IO;
using System.Security;
using Microsoft.Win32;

namespace PinoDesktop.Services;

public static class StartupService
{
    private const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ApplicationName = "PinoDesktop";

    public static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryPath);

            return key?.GetValue(ApplicationName) is string;
        }
        catch (Exception exception) when (
            exception is UnauthorizedAccessException or
            SecurityException or
            IOException)
        {
            Debug.WriteLine($"Unable to read startup preference: {exception.Message}");

            return false;
        }
    }

    public static bool SetEnabled(bool enabled)
    {
        try
        {
            if (!enabled)
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryPath, writable: true);

                key?.DeleteValue(ApplicationName, throwOnMissingValue: false);

                return true;
            }

            string? executablePath = Environment.ProcessPath;

            if (string.IsNullOrWhiteSpace(executablePath) ||
                !File.Exists(executablePath) ||
                !string.Equals(Path.GetFileName(executablePath), "Pino.exe", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string command = $"\"{executablePath}\"";

            if (command.Length > 260)
            {
                return false;
            }

            using var startupKey = Registry.CurrentUser.CreateSubKey(RegistryPath);

            startupKey.SetValue(ApplicationName, command, RegistryValueKind.String);

            return true;
        }
        catch (Exception exception) when (
            exception is UnauthorizedAccessException or
            SecurityException or
            IOException)
        {
            Debug.WriteLine($"Unable to update startup preference: {exception.Message}");

            return false;
        }
    }
}
