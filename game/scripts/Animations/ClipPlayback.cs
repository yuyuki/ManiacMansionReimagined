#nullable enable
using System;

namespace ManiacMansionReimagined.Animations;

public enum ClipRequestResult { Played, BlockedByPriority, Unavailable, SafeIdle }

/// <summary>Playback state owned by one actor; the catalog can be shared.</summary>
public sealed class ClipPlayback
{
    private readonly ClipCatalog _catalog;
    private readonly Func<ClipDefinition, bool>? _available;
    private readonly ClipDefinition _initialIdle;
    private Orientation _stableOrientation;

    public ClipPlayback(ClipCatalog catalog, Orientation orientation, Func<ClipDefinition, bool>? available = null)
    {
        _catalog = catalog;
        _available = available;
        _initialIdle = FindIdle(orientation) ?? throw new ArgumentException("A looping initial idle clip is required.", nameof(catalog));
        Current = _initialIdle;
        _stableOrientation = orientation;
    }

    public ClipDefinition Current { get; private set; }
    public AnimationPriority Priority { get; private set; } = AnimationPriority.Idle;

    public ClipRequestResult Request(string id, Orientation orientation, AnimationPriority priority, ClipFallback fallback)
    {
        if (priority < Priority)
            return ClipRequestResult.BlockedByPriority;

        var clip = FindAvailable(id, orientation);
        if (clip == null)
        {
            if (fallback == ClipFallback.Refuse)
                return ClipRequestResult.Unavailable;

            Cancel();
            return ClipRequestResult.SafeIdle;
        }

        Current = clip;
        Priority = priority;
        if (priority <= AnimationPriority.Walk && FindIdle(orientation) != null)
            _stableOrientation = orientation;
        return ClipRequestResult.Played;
    }

    public void Cancel()
    {
        Current = FindIdle(_stableOrientation) ?? _initialIdle;
        Priority = AnimationPriority.Idle;
    }

    public bool Complete(string resourceName)
    {
        if (Current.Loop || Current.ResourceName != resourceName)
            return false;

        Cancel();
        return true;
    }

    // The same clip in a mirrored orientation retains its playback phase.
    public static bool RequiresRestart(ClipDefinition? previous, ClipDefinition next) =>
        previous == null || previous.Id != next.Id || previous.ResourceName != next.ResourceName;

    private ClipDefinition? FindAvailable(string id, Orientation orientation)
    {
        var clip = _catalog.Find(id, orientation);
        return clip != null && (_available == null || _available(clip)) ? clip : null;
    }

    private ClipDefinition? FindIdle(Orientation orientation)
    {
        var idle = FindAvailable("idle", orientation);
        return idle is { Loop: true } ? idle : null;
    }
}
