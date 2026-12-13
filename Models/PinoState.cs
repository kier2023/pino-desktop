
using System.Text.Json.Serialization;

namespace PinoDesktop.Models;

public sealed record PinoState
{
    [JsonPropertyName("v")]
    public required int Version { get; init; }

    public required DateTimeOffset At { get; init; }
    public required string Name { get; init; }
    public required bool Asleep { get; init; }

    public string? Doing { get; init; }
    public string? Thought { get; init; }

    public required PinoFeeling Feeling { get; init; }
    public required PinoNeeds Needs { get; init; }
    public required PinoWorld World { get; init; }
}

public sealed record PinoFeeling
{
    public required double Mood { get; init; }
    public required double Energy { get; init; }
    public string? Words { get; init; }
}

public sealed record PinoNeeds
{
    public required double Rest { get; init; }
    public required double Curiosity { get; init; }
    public required double Social { get; init; }
    public required double Expression { get; init; }
    public required double Quiet { get; init; }
}

public sealed record PinoWorld
{
    public required string Name { get; init; }
    public required int Day { get; init; }
    public required string Time { get; init; }
}
