using System.Diagnostics;
using System.IO;
using System.Text.Json;
using PinoDesktop.Models;

namespace PinoDesktop.Services;

public static class SettingsService
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Pino"
    );

    private static readonly string SettingsPath = Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return new AppSettings();
            }

            string json = File.ReadAllText(SettingsPath);

            return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch (Exception exception) when (
            exception is IOException or
            UnauthorizedAccessException or
            JsonException)
        {
            Debug.WriteLine($"Unable to load settings: {exception.Message}");

            return new AppSettings();
        }
    }

    public static bool Save(AppSettings settings)
    {
        string temporaryPath = Path.Combine(SettingsDirectory, $"settings.{Guid.NewGuid():N}.tmp");

        try
        {
            Directory.CreateDirectory(SettingsDirectory);

            string json = JsonSerializer.Serialize(settings, JsonOptions);

            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, SettingsPath, overwrite: true);

            return true;
        }
        catch (Exception exception) when (
            exception is IOException or
            UnauthorizedAccessException or
            JsonException)
        {
            Debug.WriteLine($"Unable to save settings: {exception.Message}");

            return false;
        }
        finally
        {
            try
            {
                File.Delete(temporaryPath);
            }
            catch (Exception exception) when (
                exception is IOException or
                UnauthorizedAccessException)
            {
                Debug.WriteLine($"Unable to remove temporary settings: {exception.Message}");
            }
        }
    }
}
