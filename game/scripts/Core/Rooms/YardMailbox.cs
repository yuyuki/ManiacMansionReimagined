#nullable enable
using System;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Exterior events in seconds of game time. Only the controlled room blocks a delivery.</summary>
internal sealed class YardMailbox
{
    internal const int Garden = 1, Bedroom = 26, Fence = 44;
    internal const int Ed = -1;
    private double _clock;
    private double? _deliveryAt, _reactionAt;
    private bool _delivered;
    private bool _edAway;
    internal bool EdEnRoute { get; private set; }
    internal int? ParcelOwner { get; private set; }
    internal int? StampOwner { get; private set; }
    internal bool ParcelVisible => _delivered && ParcelOwner == null;
    internal bool Scribble { get; private set; }
    internal bool Open { get; private set; }
    internal bool FlagRaised { get; private set; }
    internal int? LetterOwner { get; private set; }
    private bool _sealed, _addressed, _stamped;
    internal bool LetterInside { get; private set; }
    internal bool Sent { get; private set; }
    internal bool StampsAttached { get; private set; } = true;
    internal bool CanDetach(int actor) => ParcelOwner == actor && StampsAttached;
    internal bool CanStamp(int actor) => LetterOwner == actor && !_stamped && StampOwner == actor;

    internal void AffixStamp(int actor)
    {
        if (!CanStamp(actor)) return;
        StampOwner = null;
        _stamped = true;
    }

    internal void FirstStairs() => _deliveryAt ??= _clock + 305;

    // Return the number of bell notifications to present, even when the yard is hidden.
    internal int Advance(double seconds, int activeRoom, bool edHome, bool busy)
    {
        if (!double.IsFinite(seconds) || seconds < 0) throw new ArgumentOutOfRangeException(nameof(seconds));
        _clock += seconds;
        int rings = 0;
        if (!_delivered && _deliveryAt is double due && _clock >= due)
        {
            if (activeRoom == Garden || activeRoom == Bedroom || !edHome || _edAway)
                _deliveryAt = NextAttempt(due, 5);
            else
            {
                _delivered = true;
                _reactionAt = due + 8;
                rings++;
            }
        }
        if (_reactionAt is double check && _clock >= check)
        {
            if (TryDepart(edHome, busy))
            {
                if (activeRoom != Garden) rings++;
            }
            else _reactionAt = NextAttempt(check, 8);
        }
        return rings;
    }

    private double NextAttempt(double due, int period) =>
        due + (Math.Floor((_clock - due) / period) + 1) * period;

    internal bool TryDepart(bool edHome, bool busy)
    {
        if (!edHome || busy || _edAway) return false;
        _edAway = EdEnRoute = true;
        _reactionAt = null;
        return true;
    }

    internal void Arrive()
    {
        if (!EdEnRoute) return;
        EdEnRoute = false;
        if (ParcelVisible) ParcelOwner = Ed;
    }

    internal void EndVisit()
    {
        EdEnRoute = false;
        ReturnHome();
    }

    internal void ReturnHome()
    {
        if (!EdEnRoute) _edAway = false;
    }

    internal void PrepareLetter(int actor, bool sealedEnvelope, bool addressed, bool stamped)
    {
        if (Sent || LetterInside || LetterOwner.HasValue && LetterOwner != actor) return;
        LetterOwner = actor;
        _sealed = sealedEnvelope;
        _addressed = addressed;
        _stamped |= stamped;
    }

    internal void LeaveGarden()
    {
        if (!LetterInside || Open || !FlagRaised) return;
        LetterInside = false;
        Sent = true;
    }

    internal bool CanDeposit(int actor) =>
        Open && LetterOwner == actor && _sealed && _addressed && _stamped;

    internal void Apply(string verb, int actor)
    {
        switch (verb)
        {
            case "open": Open = true; break;
            case "close": Open = false; break;
            case "raise": FlagRaised = true; break;
            case "lower": FlagRaised = false; break;
            case "turn" when ParcelVisible: Scribble = !Scribble; break;
            case "take" when ParcelVisible: ParcelOwner = actor; break;
            case "detach" when StampsAttached && (ParcelVisible || ParcelOwner == actor):
                StampsAttached = false;
                StampOwner = actor;
                break;
            case "send" when CanDeposit(actor):
                LetterOwner = null;
                LetterInside = true;
                break;
        }
    }

    internal sealed record State(
        double Clock, double? DeliveryAt, double? ReactionAt, bool Delivered,
        bool EdAway, bool EdEnRoute, int? ParcelOwner, int? StampOwner,
        bool Scribble, bool Open, bool FlagRaised, int? LetterOwner,
        bool Sealed, bool Addressed, bool Stamped, bool LetterInside,
        bool Sent, bool StampsAttached);

    internal State Snapshot() => new(
        _clock, _deliveryAt, _reactionAt, _delivered, _edAway,
        EdEnRoute, ParcelOwner, StampOwner, Scribble, Open,
        FlagRaised, LetterOwner, _sealed, _addressed, _stamped,
        LetterInside, Sent, StampsAttached);

    internal void Restore(State state)
    {
        _clock = state.Clock;
        _deliveryAt = state.DeliveryAt;
        _reactionAt = state.ReactionAt;
        _delivered = state.Delivered;
        _edAway = state.EdAway;
        EdEnRoute = state.EdEnRoute;
        ParcelOwner = state.ParcelOwner;
        StampOwner = state.StampOwner;
        Scribble = state.Scribble;
        Open = state.Open;
        FlagRaised = state.FlagRaised;
        LetterOwner = state.LetterOwner;
        _sealed = state.Sealed;
        _addressed = state.Addressed;
        _stamped = state.Stamped;
        LetterInside = state.LetterInside;
        Sent = state.Sent;
        StampsAttached = state.StampsAttached;
    }
}
