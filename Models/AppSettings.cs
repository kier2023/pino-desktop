namespace PinoDesktop.Models;

public sealed record AppSettings
{
    public double? WindowLeft { get; init; }
    public double? WindowTop { get; init; }
    public bool AlwaysOnTop { get; init; } = true;
    public bool AutonomousMovement { get; init; } = true;
    public bool ShowThoughtBubbles { get; init; } = true;
}
