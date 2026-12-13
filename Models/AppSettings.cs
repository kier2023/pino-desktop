using System.Text.Json.Serialization;

namespace PinoDesktop.Models;

public sealed record AppSettings
{
    public int? ScreenLeft { get; init; }
    public int? ScreenTop { get; init; }
    public int SizePercent { get; init; } = 100;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? WindowLeft { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? WindowTop { get; init; }

    public bool AlwaysOnTop { get; init; } = true;
    public bool AutonomousMovement { get; init; } = true;
    public bool ShowThoughtBubbles { get; init; } = true;
}
