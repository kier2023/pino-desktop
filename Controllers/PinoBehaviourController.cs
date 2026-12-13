
using PinoDesktop.Models;

namespace PinoDesktop.Controllers;

public static class PinoBehaviourController
{
    public static string SelectAnimation(PinoState state)
    {
        if (state.Asleep)
        {
            return "Sleep";
        }

        var activity = state.Doing?.Trim().ToLowerInvariant() ?? string.Empty;

        return activity switch
        {
            var value when StartsWithAny(value,
                "walking",
                "running",
                "heading",
                "wandering",
                "strolling",
                "making his way",
                "off for a walk"
            ) => "BirdWalk",

            var value when StartsWithAny(value,
                "eating",
                "drinking",
                "having a coffee",
                "having a drink",
                "having a snack",
                "having breakfast",
                "having lunch",
                "having dinner"
            ) => "Eat1",

            var value when StartsWithAny(value,
                "inspecting",
                "examining",
                "having a look",
                "looking at",
                "looking around",
                "investigating"
            ) => "Inspect",

            var value when StartsWithAny(value,
                "rummaging",
                "searching",
                "looking for",
                "digging",
                "sorting through",
                "going through the junk heap"
            ) => "Rummage",

            var value when StartsWithAny(value,
                "sitting",
                "resting",
                "having a sit down",
                "taking a seat",
                "having a rest",
                "relaxing"
            ) => "Sit",

            var value when StartsWithAny(value,
                "watching",
                "observing",
                "admiring",
                "looking out"
            ) => "Watch",

            _ => "Idle1"
        };
    }

    private static bool StartsWithAny(
        string activity,
        params string[] prefixes)
    {
        foreach (var prefix in prefixes)
        {
            if (!activity.StartsWith(
                prefix,
                StringComparison.Ordinal))
            {
                continue;
            }

            if (activity.Length == prefix.Length ||
                char.IsWhiteSpace(activity[prefix.Length]) ||
                char.IsPunctuation(activity[prefix.Length]))
            {
                return true;
            }
        }

        return false;
    }
}
