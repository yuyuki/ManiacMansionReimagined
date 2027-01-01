#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Shared cassette, room effects, and individually owned lounge items.</summary>
internal sealed class LoungeState
{
    internal const string Cassette = "cassette";
    internal const string RustyKey = "rusty_key";
    internal const string Tube = "tube";
    internal const string Tools = "tools";
    private const int PartySize = 3;
    private readonly HashSet<string>[] _bags = Enumerable.Range(0, PartySize)
        .Select(_ => new HashSet<string>(StringComparer.Ordinal)).ToArray();

    internal bool PanelOpen { get; set; }
    internal bool DrawerOpen { get; private set; }
    internal bool RadioOpen { get; private set; }
    internal bool RadioOn { get; private set; }
    internal bool TubeInstalled { get; private set; } = true;
    internal bool LeftLampOn { get; set; }
    internal bool RightLampOn { get; set; }
    internal bool PhoneRepaired { get; private set; }

    internal bool LibraryLit(bool flashlightPresent) => LeftLampOn || RightLampOn || flashlightPresent;

    internal bool OpenRadio()
    {
        if (RadioOpen) return false;
        RadioOn = false;
        RadioOpen = true;
        return true;
    }

    internal bool CloseRadio()
    {
        if (!RadioOpen) return false;
        RadioOpen = false;
        return true;
    }

    internal bool SetRadioPower(bool on)
    {
        RadioOpen = false;
        RadioOn = on && TubeInstalled;
        return RadioOn == on;
    }

    internal bool TakeTube(int actor, string character)
    {
        if (!RadioOpen || !TubeInstalled || character != "bernard" || !ValidActor(actor)) return false;
        TubeInstalled = false;
        _bags[actor].Add(Tube);
        return true;
    }

    internal bool InstallTube(int actor, string? item)
    {
        if (!RadioOpen || TubeInstalled || item != Tube || !ValidActor(actor) || !_bags[actor].Remove(Tube)) return false;
        TubeInstalled = true;
        return true;
    }

    internal string RepairPhone(int actor, string character, string? item)
    {
        if (PhoneRepaired) return "phoneAlreadyFixed";
        if (character is not ("bernard" or "jeff")) return "phoneRefused";
        if (item != Tools || !HasItem(actor, Tools)) return "needTools";
        PhoneRepaired = true;
        return "phoneRepaired";
    }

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
        bool ChandelierBroken, bool KeyTaken, int? KeyOwner, string[][] Bags, bool DrawerOpen = false, bool PanelOpen = false,
        bool RadioOpen = false, bool RadioOn = false, bool LeftLampOn = false, bool RightLampOn = false, bool PhoneRepaired = false);

    internal IReadOnlyList<string> Bag(int actor) => ValidActor(actor) ? _bags[actor].ToArray() : [];

#if DEBUG
    internal void GrantTestItem(int actor, string item, int track = 0)
    {
        if (!ValidActor(actor) || item is not (Cassette or RustyKey or Tools) || track is not (0 or 25 or 44)) return;
        if (item == Cassette) TurnOff();
        foreach (var bag in _bags) bag.Remove(item);
        if (item == Cassette)
        {
            TapeTrack = track;
            TapeAvailable = TapeInserted = false;
            TapeOwner = actor;
        }
        else if (item == RustyKey) { KeyTaken = true; KeyOwner = actor; }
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
        if (!LeftWindowBroken && PlaybackSeconds >= 4) { LeftWindowBroken = true; changed = true; }
        if (!RightWindowBroken && PlaybackSeconds >= 5) { RightWindowBroken = true; changed = true; }
        if (!ChandelierBroken && PlaybackSeconds >= 6)
        {
            ChandelierBroken = true;
            LeftWindowBroken = true;
            RightWindowBroken = true;
            changed = true;
        }
        if (before < 7 && PlaybackSeconds >= 7) changed = true;
        if (PlaybackSeconds >= 300) { TurnOff(); changed = true; }
        return changed;
    }

    internal State Snapshot() => new(TapeAvailable, TapeInserted, TapeOwner, TapeTrack, PlayerOn,
        PlayingCall, PlaybackSeconds, LeftWindowBroken, RightWindowBroken, ChandelierBroken,
        KeyTaken, KeyOwner, _bags.Select(bag => bag.ToArray()).ToArray(), DrawerOpen, PanelOpen,
        RadioOpen, RadioOn, LeftLampOn, RightLampOn, PhoneRepaired);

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

        // The tube lives in exactly one place. Legacy saves have no tube in any bag.
        bool toolsHeld = false;
        TubeInstalled = true;
        for (int i = 0; i < PartySize; i++)
        {
            _bags[i].Clear();
            foreach (string item in state.Bags[i] ?? [])
            {
                if (item == Tube && TubeInstalled)
                {
                    TubeInstalled = false;
                    _bags[i].Add(Tube);
                }
                if (item == Tools && !toolsHeld)
                {
                    toolsHeld = true;
                    _bags[i].Add(Tools);
                }
            }
            if (!state.TapeInserted && !state.TapeAvailable && state.TapeOwner == i) _bags[i].Add(Cassette);
            if (state.KeyOwner == i) _bags[i].Add(RustyKey);
        }
        RadioOpen = state.RadioOpen;
        RadioOn = state.RadioOn && !RadioOpen && TubeInstalled;
        LeftLampOn = state.LeftLampOn;
        RightLampOn = state.RightLampOn;
        PhoneRepaired = state.PhoneRepaired;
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
