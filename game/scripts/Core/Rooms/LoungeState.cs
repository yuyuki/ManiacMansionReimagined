using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Shared cassette, room effects, and individually owned lounge items.</summary>
internal sealed class LoungeState
{
    internal const string Cassette = "cassette";
    internal const string RustyKey = "rusty_key";
    private const int PartySize = 3;
    private readonly HashSet<string>[] _bags = Enumerable.Range(0, PartySize)
        .Select(_ => new HashSet<string>(StringComparer.Ordinal)).ToArray();

    internal bool PanelOpen { get; set; }
    internal bool DrawerOpen { get; private set; }

    internal bool OpenDrawer()
    {
        if (PlayerOn || DrawerOpen) return false;
        DrawerOpen = true;
        return true;
    }

    internal bool CloseDrawer()
    {
        if (!DrawerOpen) return false;
        DrawerOpen = false;
        return true;
    }

    internal bool TapeAvailable { get; private set; } = true;
    internal bool TapeInserted { get; private set; }
    internal int? TapeOwner { get; private set; }
    internal int TapeTrack { get; private set; } // 0 = blank (original script 104)
    internal bool PlayerOn { get; private set; }
    internal bool PlayingCall { get; private set; }
    internal double PlaybackSeconds { get; private set; }
    internal bool LeftWindowBroken { get; private set; }
    internal bool RightWindowBroken { get; private set; }
    internal bool ChandelierBroken { get; private set; }
    internal bool KeyTaken { get; private set; }
    internal int? KeyOwner { get; private set; }

    internal sealed record State(bool TapeAvailable, bool TapeInserted, int? TapeOwner, int TapeTrack,
        bool PlayerOn, bool PlayingCall, double PlaybackSeconds, bool LeftWindowBroken, bool RightWindowBroken,
        bool ChandelierBroken, bool KeyTaken, int? KeyOwner, string[][] Bags, bool DrawerOpen = false, bool PanelOpen = false);

    internal IReadOnlyList<string> Bag(int actor) => ValidActor(actor) ? _bags[actor].ToArray() : [];

#if DEBUG
    internal void GrantTestItem(int actor, string item, bool recorded = false)
    {
        if (item == Cassette) TurnOff();
        foreach (var bag in _bags) bag.Remove(item);
        if (item == Cassette)
        {
            TapeTrack = recorded ? 25 : 0;
            TapeAvailable = TapeInserted = false;
            TapeOwner = actor;
        }
        else { KeyTaken = true; KeyOwner = actor; }
        _bags[actor].Add(item);
    }
#endif

    internal bool TakeTape(int actor)
    {
        if (!ValidActor(actor) || !PanelOpen || !TapeAvailable || TapeInserted || !_bags[actor].Add(Cassette)) return false;
        // Older saves can still assign the call to the uncollected library tape.
        TapeTrack = 0;
        TapeAvailable = false;
        TapeOwner = actor;
        return true;
    }

    internal bool InsertTape(int actor)
    {
        if (!ValidActor(actor) || !DrawerOpen || PlayerOn || TapeInserted || !_bags[actor].Remove(Cassette)) return false;
        TapeAvailable = false;
        CloseDrawer();
        TapeInserted = true;
        TapeOwner = actor;
        return true;
    }

    internal bool TurnOn()
    {
        if (DrawerOpen || !TapeInserted || PlayerOn) return false;
        PlayerOn = true;
        PlayingCall = TapeTrack == 25;
        PlaybackSeconds = 0;
        return true;
    }

    internal bool TurnOff()
    {
        if (!PlayerOn) return false;
        PlayerOn = false;
        PlayingCall = false;
        PlaybackSeconds = 0;
        return true;
    }

    internal bool RemoveTape(int actor)
    {
        if (!ValidActor(actor) || !TapeInserted || PlayerOn || !_bags[actor].Add(Cassette)) return false;
        TapeInserted = false;
        DrawerOpen = true;
        TapeOwner = actor;
        return true;
    }

    internal bool TakeKey(int actor)
    {
        if (!ValidActor(actor) || !ChandelierBroken || KeyTaken) return false;
        KeyTaken = true;
        KeyOwner = actor;
        _bags[actor].Add(RustyKey);
        return true;
    }

    internal bool HasItem(int actor, string item) => ValidActor(actor) && _bags[actor].Contains(item);

    internal bool Advance(double delta)
    {
        if (!PlayingCall || delta <= 0) return false;
        double before = PlaybackSeconds;
        PlaybackSeconds = Math.Min(300, before + delta);
        bool changed = false;
        if (before < 4 && PlaybackSeconds >= 4) { LeftWindowBroken = true; changed = true; }
        if (before < 5 && PlaybackSeconds >= 5) { RightWindowBroken = true; changed = true; }
        if (before < 6 && PlaybackSeconds >= 6)
        {
            ChandelierBroken = true;
            LeftWindowBroken = true;
            RightWindowBroken = true;
            changed = true;
        }
        if (PlaybackSeconds >= 300) { TurnOff(); changed = true; }
        return changed;
    }

    internal State Snapshot() => new(TapeAvailable, TapeInserted, TapeOwner, TapeTrack, PlayerOn,
        PlayingCall, PlaybackSeconds, LeftWindowBroken, RightWindowBroken, ChandelierBroken,
        KeyTaken, KeyOwner, _bags.Select(bag => bag.ToArray()).ToArray(), DrawerOpen, PanelOpen);

    internal void Restore(State state)
    {
        if (state is null || state.Bags is not { Length: PartySize }
            || state.TapeTrack is not (0 or 25 or 44) || state.PlaybackSeconds is < 0 or > 300
            || (state.TapeInserted && (!state.TapeOwner.HasValue || state.TapeAvailable))
            || (state.PlayerOn && (state.DrawerOpen || !state.TapeInserted))
            || (state.PlayingCall && (!state.PlayerOn || state.TapeTrack != 25))
            || (state.KeyTaken != state.KeyOwner.HasValue)
            || state.TapeOwner is int tapeOwner && !ValidActor(tapeOwner)
            || state.KeyOwner is int keyOwner && !ValidActor(keyOwner))
            throw new ArgumentException("Invalid lounge state.");

        for (int i = 0; i < PartySize; i++)
        {
            _bags[i].Clear();
            foreach (string item in state.Bags[i] ?? [])
                if (item is Cassette or RustyKey) _bags[i].Add(item);
        }
        DrawerOpen = state.DrawerOpen;
        PanelOpen = state.PanelOpen;
        TapeAvailable = state.TapeAvailable;
        TapeInserted = state.TapeInserted;
        TapeOwner = state.TapeOwner;
        TapeTrack = state.TapeTrack;
        PlayerOn = state.PlayerOn;
        PlayingCall = state.PlayingCall;
        PlaybackSeconds = state.PlaybackSeconds;
        LeftWindowBroken = state.LeftWindowBroken;
        RightWindowBroken = state.RightWindowBroken;
        ChandelierBroken = state.ChandelierBroken;
        KeyTaken = state.KeyTaken;
        KeyOwner = state.KeyOwner;
    }

    private static bool ValidActor(int actor) => actor >= 0 && actor < PartySize;
}
