#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Shared door and prop states for rooms 04 and 08, with individually owned badge.</summary>
internal sealed class PrisonState
{
    private const int PartySize = 3;
    internal bool EntryUnlocked { get; private set; }
    internal bool EntryOpen { get; private set; }
    internal double BrickSeconds { get; private set; }
    internal bool OuterOpen { get; private set; }
    internal bool TopLockOpen { get; private set; }
    internal bool BottomLockOpen { get; private set; }
    internal bool InnerOpen { get; private set; }
    internal bool InnerLocked { get; private set; } = true;
    internal bool BadgeAvailable { get; private set; } = true;
    internal int? BadgeOwner { get; private set; }
    internal bool SkeletonCommented { get; private set; }
    private readonly HashSet<string>[] _bags = Enumerable.Range(0, PartySize)
        .Select(_ => new HashSet<string>(StringComparer.Ordinal)).ToArray();

    internal sealed record State(bool EntryUnlocked, bool EntryOpen, double BrickSeconds, bool OuterOpen,
        bool TopLockOpen, bool BottomLockOpen, bool InnerOpen, bool InnerLocked, bool BadgeAvailable,
        int? BadgeOwner, bool SkeletonCommented, string[][] Bags);

    internal IReadOnlyList<string> Bag(int actor) => ValidActor(actor) ? _bags[actor].ToArray() : [];
    internal bool HasItem(int actor, string item) => ValidActor(actor) && _bags[actor].Contains(item);

    internal bool UseRustyKey(int actor, bool hasKey)
    {
        if (!ValidActor(actor) || !hasKey) return false;
        EntryUnlocked = true;
        EntryOpen = true;
        BrickSeconds = 0;
        return true;
    }

    internal bool OpenEntry()
    {
        if (!EntryUnlocked) return false;
        EntryOpen = true;
        BrickSeconds = 0;
        return true;
    }

    internal void CloseEntry()
    {
        EntryOpen = false;
        BrickSeconds = 0;
    }

    internal bool PushBrick()
    {
        if (EntryOpen) return false;
        EntryOpen = true;
        BrickSeconds = 3;
        return true;
    }

    internal bool OpenOuter() => OuterOpen = TopLockOpen && BottomLockOpen;

    internal bool UseGlowingKey(string target, string? item)
    {
        if (item != "glowing_key") return false;
        switch (target)
        {
            case "topLock": TopLockOpen = true; break;
            case "bottomLock": BottomLockOpen = true; break;
            default: return false;
        }
        if (TopLockOpen && BottomLockOpen) OuterOpen = true;
        return true;
    }

    internal bool ClosePadlock(string target)
    {
        switch (target)
        {
            case "topLock": TopLockOpen = false; break;
            case "bottomLock": BottomLockOpen = false; break;
            default: return false;
        }
        OuterOpen = false;
        return true;
    }

    internal bool CloseOuter()
    {
        OuterOpen = false;
        return true;
    }

#if DEBUG
    internal void GrantTestItem(int actor, string item)
    {
        foreach (var bag in _bags) bag.Remove(item);
        if (item == "badge") { BadgeAvailable = false; BadgeOwner = actor; }
        _bags[actor].Add(item);
    }
#endif

    internal bool TakeBadge(int actor)
    {
        if (!ValidActor(actor) || !BadgeAvailable) return false;
        BadgeAvailable = false;
        BadgeOwner = actor;
        return _bags[actor].Add("badge");
    }

    internal string? ReadBadge(int actor) => HasItem(actor, "badge") ? "badgeRead" : null;

    internal bool SkeletonLook()
    {
        bool first = !SkeletonCommented;
        SkeletonCommented = true;
        return first;
    }

    internal bool OpenInner() => false; // The keypad and lab are outside this playable scope.
    internal bool CloseInner()
    {
        InnerOpen = false;
        InnerLocked = true;
        return true;
    }

    internal bool Advance(double delta)
    {
        if (BrickSeconds <= 0 || delta <= 0) return false;
        BrickSeconds = Math.Max(0, BrickSeconds - delta);
        if (BrickSeconds == 0) { EntryOpen = false; return true; }
        return false;
    }

    internal State Snapshot() => new(EntryUnlocked, EntryOpen, BrickSeconds, OuterOpen, TopLockOpen,
        BottomLockOpen, InnerOpen, InnerLocked, BadgeAvailable, BadgeOwner, SkeletonCommented,
        _bags.Select(bag => bag.ToArray()).ToArray());

    internal void Restore(State state)
    {
        if (state is null || state.Bags is not { Length: PartySize } || state.BrickSeconds is < 0 or > 3
            || state.BrickSeconds > 0 && !state.EntryOpen
            || state.OuterOpen && !(state.TopLockOpen && state.BottomLockOpen)
            || state.BadgeAvailable == state.BadgeOwner.HasValue
            || state.BadgeOwner is int owner && !ValidActor(owner))
            throw new ArgumentException("Invalid prison state.");
        for (int i = 0; i < PartySize; i++)
        {
            _bags[i].Clear();
            foreach (string item in state.Bags[i] ?? [])
                if (item == "badge") _bags[i].Add(item);
#if DEBUG
                else if (item == "glowing_key") _bags[i].Add(item);
#endif
        }
        EntryUnlocked = state.EntryUnlocked;
        EntryOpen = state.EntryOpen;
        BrickSeconds = state.BrickSeconds;
        OuterOpen = state.OuterOpen;
        TopLockOpen = state.TopLockOpen;
        BottomLockOpen = state.BottomLockOpen;
        InnerOpen = state.InnerOpen;
        InnerLocked = state.InnerLocked;
        BadgeAvailable = state.BadgeAvailable;
        BadgeOwner = state.BadgeOwner;
        SkeletonCommented = state.SkeletonCommented;
    }

    private static bool ValidActor(int actor) => actor >= 0 && actor < PartySize;
}
