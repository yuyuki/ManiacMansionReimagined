#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ManiacMansionReimagined.Animations;

public enum Orientation { Front, Back, Right, Left }
public enum AnimationPriority { Idle, Walk, Action, Cinematic, Terminal }
public enum ClipFallback { SafeIdle, Refuse }
public readonly record struct RoomAnchor(float X, float Y);

/// <summary>Immutable presentation data. Anchors are relative to the actor origin in room pixels.</summary>
public sealed class ClipDefinition
{
    public string Id { get; }
    public Orientation Orientation { get; }
    public string ResourceName { get; }
    public float Duration { get; }
    public bool Loop { get; }
    public bool Mirror { get; }
    public IReadOnlyDictionary<string, RoomAnchor> Anchors { get; }
    public IReadOnlyDictionary<string, float> Markers { get; }
    public ClipFallback Fallback { get; }

    public ClipDefinition(string id, Orientation orientation, string resourceName, float duration,
        bool loop, bool mirror, ClipFallback fallback,
        IDictionary<string, RoomAnchor>? anchors = null, IDictionary<string, float>? markers = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);
        if (!float.IsFinite(duration) || duration <= 0)
            throw new ArgumentOutOfRangeException(nameof(duration));
        if (!Enum.IsDefined(orientation) || !Enum.IsDefined(fallback))
            throw new ArgumentException("Invalid clip orientation or fallback.");

        var anchorCopy = new Dictionary<string, RoomAnchor>(anchors ?? new Dictionary<string, RoomAnchor>(), StringComparer.Ordinal);
        foreach (var (name, point) in anchorCopy)
            if (string.IsNullOrWhiteSpace(name) || !float.IsFinite(point.X) || !float.IsFinite(point.Y))
                throw new ArgumentException("Invalid room anchor.", nameof(anchors));

        var markerCopy = new Dictionary<string, float>(markers ?? new Dictionary<string, float>(), StringComparer.Ordinal);
        foreach (var (name, seconds) in markerCopy)
            if (string.IsNullOrWhiteSpace(name) || !float.IsFinite(seconds) || seconds < 0 || seconds > duration)
                throw new ArgumentException("Invalid clip marker.", nameof(markers));

        Id = id;
        Orientation = orientation;
        ResourceName = resourceName;
        Duration = duration;
        Loop = loop;
        Mirror = mirror;
        Fallback = fallback;
        Anchors = new ReadOnlyDictionary<string, RoomAnchor>(anchorCopy);
        Markers = new ReadOnlyDictionary<string, float>(markerCopy);
    }
}

/// <summary>Available clips for a rig, indexed by stable identifier and orientation.</summary>
public sealed class ClipCatalog
{
    private readonly Dictionary<(string, Orientation), ClipDefinition> _clips = new();

    public ClipCatalog(IEnumerable<ClipDefinition> clips)
    {
        foreach (var clip in clips)
            _clips.Add((clip.Id, clip.Orientation), clip);
    }

    public ClipDefinition? Find(string id, Orientation orientation) =>
        _clips.GetValueOrDefault((id, orientation));

    public bool Supports(string id, Orientation orientation) => Find(id, orientation) != null;

    public static ClipCatalog Profile(float idleDuration, float walkDuration)
    {
        var anchors = new Dictionary<string, RoomAnchor> { ["ground"] = new(0, 0) };
        var clips = new List<ClipDefinition>();
        foreach (var direction in new[] { Orientation.Right, Orientation.Left })
        {
            var mirror = direction == Orientation.Left;
            clips.Add(new("idle", direction, "idle", idleDuration, true, mirror, ClipFallback.Refuse, anchors));
            clips.Add(new("walk", direction, "walk", walkDuration, true, mirror, ClipFallback.Refuse, anchors));
        }
        return new ClipCatalog(clips);
    }
}
