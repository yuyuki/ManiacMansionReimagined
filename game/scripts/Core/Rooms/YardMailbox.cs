#nullable enable
using System;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Exterior events in seconds of game time. Only the controlled room blocks a delivery.</summary>
internal sealed class YardMailbox
{
    internal const int Garden = 1, Hall = 10, Bedroom = 26, Fence = 44;
    internal const int Ed = -1;
    private double _clock;
    private double? _deliveryAt, _reactionAt;
    private bool _delivered;
    private bool _edAway;
    internal bool EdEnRoute { get; private set; }
    private bool _heardBefore;

    // The visit clock starts at contact. Bedroom and follow-up share it, so
    // following Ed through a room boundary never delays his arrival.
    internal sealed record Trip(bool Repeat, double Time = 0, double? FollowAt = null)
    {
        internal const int UpperStairs = 5, VaultHall = 15, Landing = 27, Foyer = 32, Arrival = 41;
        internal double RoomTime => Travel - (Room switch
        {
            12 => UpperStairs, 13 => VaultHall, 11 => Landing, 10 => Foyer, _ => 0
        });
        // Turn and speak on the first visit, walk, open, cross.
        internal double Walk => Time - (Repeat ? 3 : 5);
        internal double Start => (Repeat ? 3 : 5) + 3 + 1 + 1.5;
        internal double Travel => Time - Start;
        internal double Opening => Travel - Arrival - 1;
        internal double? Follow => Time - FollowAt;
        internal int Room => Travel switch
        {
            < 0 => Bedroom,
            < UpperStairs => 38,
            < VaultHall => 12,
            < Landing => 13,
            < Foyer => 11,
            < Arrival => 10,
            _ => Garden
        };
        internal int Camera => Time >= 3 && Travel < Arrival && (Travel < 0 || Follow >= 0) ? Room : 0;
        internal string? Line => Camera switch
        {
            Bedroom when Walk < 0 => "bellHeard",
            Bedroom when Walk < 3 => Repeat ? "bellAgain" : "bellPackage",
            not 0 when Follow is >= 2 and < 4 => "bellComing",
            _ => null
        };
    }

    internal Trip? Journey { get; private set; }
    internal int Interior => Journey?.Camera ?? 0;
    internal string? BellLine => Journey?.Line;
    internal bool AtDoor => Journey?.Opening >= 0;

    internal void Ring(bool edHome, bool busy)
    {
        if (ParcelOwner == Ed) return;
        if (Journey is { Travel: < Trip.Arrival, FollowAt: null } trip)
            Journey = trip with { FollowAt = Math.Max(trip.Start, trip.Time + 3) };
        else TryDepart(edHome, busy);
    }

    internal void SkipInterior()
    {
        if (Journey is not { Camera: > 0 } trip) return;
        Journey = trip.Camera == Bedroom ? trip with { Time = trip.Start } : trip with { FollowAt = null };
    }

    private void AdvanceTrip(double seconds)
    {
        if (Journey is not { } trip || seconds == 0) return;
        // Remove floating point drift at exact 30/60 Hz script boundaries.
        double time = trip.Time + seconds;
        double halfSecond = Math.Round(time * 2) / 2;
        if (Math.Abs(time - halfSecond) < 1e-9) time = halfSecond;
        if (trip.FollowAt is double at)
        {
            double elapsed = time - at;
            if (Math.Abs(elapsed - Math.Round(elapsed)) < 1e-9) time = at + Math.Round(elapsed);
        }
        Journey = trip with { Time = time };
        if (Journey.Travel >= Trip.Arrival)
            Journey = Journey with { FollowAt = null };
    }

    internal bool EdFriendly { get; private set; }

    internal bool GiveParcel(int actor)
    {
        if (ParcelOwner != actor) return false;
        ParcelOwner = Ed;
        EdFriendly = true;
        return true;
    }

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
#if DEBUG
    internal void GrantTestItem(int actor, string item)
    {
        switch (item)
        {
            case "parcel": _delivered = true; _deliveryAt = null; ParcelOwner = actor; break;
            case "letter": Sent = LetterInside = false; LetterOwner = actor; _sealed = _addressed = true; break;
            case "stamps": StampsAttached = false; StampOwner = actor; break;
        }
    }
#endif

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
        AdvanceTrip(seconds);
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
                AdvanceTrip(_clock - check);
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
        if (!edHome || busy || _edAway || ParcelOwner == Ed) return false;
        Journey = new(_heardBefore);
        _heardBefore = true;
        _edAway = EdEnRoute = true;
        _reactionAt = null;
        return true;
    }

    internal void Arrive()
    {
        if (!EdEnRoute) return;
        Journey = null;
        EdEnRoute = false;
        if (ParcelVisible) ParcelOwner = Ed;
    }

    internal void EndVisit()
    {
        Journey = null;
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
        bool Sent, bool StampsAttached, bool HeardBefore = false, Trip? Journey = null, bool EdFriendly = false);

    internal State Snapshot() => new(
        _clock, _deliveryAt, _reactionAt, _delivered, _edAway,
        EdEnRoute, ParcelOwner, StampOwner, Scribble, Open,
        FlagRaised, LetterOwner, _sealed, _addressed, _stamped,
        LetterInside, Sent, StampsAttached, _heardBefore, Journey, EdFriendly);

    internal void Restore(State state, bool edWaiting = false, double visitTime = 0)
    {
        _clock = state.Clock;
        _deliveryAt = state.DeliveryAt;
        _reactionAt = state.ReactionAt;
        _delivered = state.Delivered;
        _edAway = state.EdAway;
        Journey = state.Journey;
        // Version 1 used VisitTime for both the initial three seconds and the outside wait.
        if (state.EdEnRoute && !edWaiting && Journey == null)
            Journey = new Trip(false, Math.Clamp(visitTime, 0, 3));
        _heardBefore = state.HeardBefore || state.EdEnRoute;
        EdEnRoute = state.EdEnRoute;
        EdFriendly = state.EdFriendly;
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
