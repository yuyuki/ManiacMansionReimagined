#nullable enable
using System.Collections.Generic;

namespace ManiacMansionReimagined.Animations;

/// <summary>Script 126. Walk destinations are horizontal offsets from each actor's own mark.</summary>
internal static class OpeningBriefing
{
    internal readonly record struct Cue(string Actor, string? Line, float Offset = 0);

    internal static IEnumerable<Cue> Sequence(IReadOnlySet<string> cast)
    {
        yield return new("dave", "mansion");
        yield return new("dave", null, -220);
        yield return new("dave", "sandy");
        yield return new("dave", null);
        yield return new("dave", "danger");
        if (cast.Contains("bernard"))
        {
            yield return new("bernard", "leaving");
            yield return new("bernard", null, 360);
            yield return new("dave", "recall");
            yield return new("bernard", "okay");
            yield return new("bernard", null);
        }
        foreach (var friend in new[] { "razor", "syd", "jeff", "michael" })
            if (cast.Contains(friend)) yield return new(friend, friend);
        yield return new("dave", "rescue");
    }
}
