#nullable enable
using System.Collections.Generic;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>A single key location, independent of the shared lock and the moving door.</summary>
internal sealed class YardEntrance
{
    internal YardMailbox Mail { get; } = new();
    private readonly HashSet<int> _strong = [];
    private bool _toolsUsed;
    internal bool Lifted { get; private set; }
    internal bool InMailbox { get; private set; }
    internal int? KeyOwner { get; private set; }
    internal string MailboxContents => (InMailbox, Mail.LetterInside) switch
    {
        (true, true) => "keyAndLetter",
        (true, false) => "keyInside",
        (false, true) => "letterInside",
        _ => "empty"
    };
    internal bool KeyOnMat => Lifted && KeyOwner == null && !InMailbox;
    internal bool DoorOpen { get; private set; }
    private bool _locked = true;
    private bool? _lockBeforePassage;
    private bool LockedForPlayer => _lockBeforePassage ?? _locked;

    // Ed uses the inside lock. The player's key and any prior unlock stay intact.
    internal void BeginEdPassage()
    {
        _lockBeforePassage ??= _locked;
        _locked = false;
    }

    internal void EndEdPassage()
    {
        if (_lockBeforePassage is bool locked) _locked = locked;
        _lockBeforePassage = null;
    }

    internal void SetFromInside(bool open)
    {
        DoorOpen = open;
        _locked = false;
        if (_lockBeforePassage.HasValue) _lockBeforePassage = false;
    }

    internal bool VentOpen { get; private set; }

#if DEBUG
    internal void GrantTestItem(int actor, string item)
    {
        if (item == "key") { KeyOwner = actor; InMailbox = false; }
        else Mail.GrantTestItem(actor, item);
    }
#endif

    internal void GiveStrength(int actor) => _strong.Add(actor);
    internal void UseTools() => _toolsUsed = true;
    internal void SetVentFromBelow(bool open) => VentOpen = open;

    internal IEnumerable<string> Bag(int actor)
    {
        if (KeyOwner == actor) yield return "key";
        if (Mail.ParcelOwner == actor) yield return "parcel";
        if (Mail.StampOwner == actor) yield return "stamps";
        if (Mail.LetterOwner == actor) yield return "letter";
    }

    internal IEnumerable<string> Choices(string target, int actor)
    {
        switch (target)
        {
            case "mat":
                if (!Lifted) yield return "turn";
                yield break;
            case "door":
                yield return DoorOpen ? "close" : LockedForPlayer && KeyOwner == actor ? "unlock" : "open";
                break;
            case "key":
                if (KeyOnMat || InMailbox && Mail.Open) yield return "take";
                break;
            case "mailbox":
                yield return Mail.Open ? "close" : "open";
                if (Mail.Open && KeyOwner == actor) yield return "depositKey";
                if (Mail.Open && Mail.LetterOwner == actor) yield return "send";
                break;
            case "flag": yield return Mail.FlagRaised ? "lower" : "raise"; break;
            case "parcel":
                if (!Mail.ParcelVisible) yield break;
                yield return "turn";
                yield return "take";
                if (Mail.StampsAttached) yield return "detach";
                break;
            case "vent":
                yield return "tap";
                yield return VentOpen ? "close" : "open";
                break;
            case "bell": yield return "ring"; break;
            case "shrubs": yield return "part"; break;
        }
        yield return "inspect";
    }

    internal string? Refusal(string target, string verb, int actor) => (target, verb) switch
    {
        ("door", "open") when LockedForPlayer => "locked",
        ("mailbox", "send") when !Mail.CanDeposit(actor) => "unsent",
        ("vent", "open") when !_toolsUsed && !_strong.Contains(actor) => "rust",
        _ => null
    };

    // Revalidate the exact command at contact. A late marker must not toggle a newer state.
    internal bool Contact(string target, string verb, int actor, bool edHome, bool busy)
    {
        if (verb == "inspect" || !System.Linq.Enumerable.Contains(Choices(target, actor), verb)
            || Refusal(target, verb, actor) != null) return false;
        switch (target)
        {
            case "mat": Lifted = true; break;
            case "key":
                KeyOwner = actor;
                InMailbox = false;
                break;
            case "door":
                DoorOpen = verb != "close";
                if (_lockBeforePassage.HasValue) _lockBeforePassage = false;
                _locked = false;
                break;
            case "mailbox" when verb == "depositKey":
                KeyOwner = null;
                InMailbox = true;
                break;
            case "vent" when verb != "tap": VentOpen = verb == "open"; break;
            case "bell": Mail.Ring(edHome, busy); break;
            case "mailbox" or "flag" or "parcel": Mail.Apply(verb, actor); break;
        }
        return true;
    }

    internal sealed record State(
        bool ToolsUsed, bool Lifted, bool InMailbox, int? KeyOwner,
        bool DoorOpen, bool Locked, bool VentOpen, int[] Strong,
        YardMailbox.State Mail);

    internal State Snapshot() => new(
        _toolsUsed, Lifted, InMailbox, KeyOwner, DoorOpen,
        _locked, VentOpen, [.. _strong], Mail.Snapshot());

    internal void Restore(State state, bool edWaiting = false, double visitTime = 0)
    {
        _toolsUsed = state.ToolsUsed;
        Lifted = state.Lifted;
        InMailbox = state.InMailbox;
        KeyOwner = state.KeyOwner;
        DoorOpen = state.DoorOpen;
        _locked = state.Locked;
        VentOpen = state.VentOpen;
        _strong.Clear();
        _strong.UnionWith(state.Strong);
        Mail.Restore(state.Mail, edWaiting, visitTime);
    }
}
