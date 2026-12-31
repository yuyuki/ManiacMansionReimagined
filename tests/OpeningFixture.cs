using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined;

// Included only by tests/Dialogue.targets. Simulate the missing interior stairs trigger.
public partial class Opening
{
    // Let AdvanceEd select the controlled room while another youth stays behind.
    // Keep Ed's separate visit out of the long pose checks after delivery.
    private bool PrepareGardenDelay()
    {
        _entrance.Mail.FirstStairs();
        AdvanceEd(305);
        return !_entrance.Mail.ParcelVisible;
    }

    private bool PrepareFenceRetry()
    {
        AdvanceEd(5);
        var mail = _entrance.Mail;
        mail.Restore(mail.Snapshot() with { ReactionAt = null });
        return mail.ParcelVisible;
    }

    private void PrepareExterior()
    {
        var mail = _entrance.Mail;
        mail.PrepareLetter(_active, true, true, false);
        _entrance.GiveStrength(_active);
    }

    private bool ApproachingProp() => _arrival != null;
    private bool HandlingProp() => _playing;
    private bool LetterSent() => _entrance.Mail.Sent;
    private string BagItems() => string.Join(",", _entrance.Bag(_active));
    private string LookDirection() => _party[_active].Facing.ToString();

    private void PrepareTools() => _entrance.UseTools();

    private void PrepareFromBelow()
    {
        _entrance.SetVentFromBelow(true);
        RefreshYard();
    }

    private bool ExteriorAtRest() => !_playing && _arrival == null && !_party[_active].IsMoving;

    private bool CheckLetterRequirements()
    {
        var yard = new YardEntrance();
        bool Deposit(int actor) => yard.Contact("mailbox", "send", actor, true, false);
        yard.Mail.Apply("open", 0);
        if (Deposit(0)) return false;
        yard.Mail.PrepareLetter(0, false, true, true);
        if (Deposit(0)) return false;
        yard.Mail.PrepareLetter(0, true, false, true);
        if (Deposit(0)) return false;
        yard.Mail.PrepareLetter(0, true, true, true);
        if (Deposit(1)) return false;
        yard.Mail.Apply("close", 0);
        if (Deposit(0)) return false;
        yard.Mail.Apply("open", 0);
        if (!Deposit(0) || Deposit(0)) return false;
        yard.Mail.Apply("close", 0);
        yard.Mail.Apply("raise", 0);
        yard.Mail.LeaveGarden();
        yard.Mail.LeaveGarden();
        yard.Mail.PrepareLetter(0, true, true, true);
        return yard.Mail.Sent && !yard.Mail.LetterInside && yard.Mail.LetterOwner == null;
    }

    private string CheckPrisonRules()
    {
        var wrongTrack = new LoungeState { PanelOpen = true };
        wrongTrack.Restore(wrongTrack.Snapshot() with { TapeTrack = 25 });
        if (!wrongTrack.TakeTape(0) || wrongTrack.InsertTape(0) || !wrongTrack.OpenDrawer()
            || !wrongTrack.InsertTape(0) || wrongTrack.TapeTrack != 0 || !wrongTrack.TurnOn()
            || wrongTrack.Advance(10) || wrongTrack.PlayingCall || !wrongTrack.TurnOff()) return "blank cassette";
        wrongTrack.Restore(wrongTrack.Snapshot() with { TapeTrack = 44 });
        if (!wrongTrack.TurnOn() || wrongTrack.PlayingCall || wrongTrack.Advance(10)
            || wrongTrack.LeftWindowBroken || wrongTrack.RightWindowBroken || wrongTrack.ChandelierBroken
            || wrongTrack.RemoveTape(1)) return "wrong recording";
        if (!wrongTrack.TurnOff() || !wrongTrack.TapeInserted || wrongTrack.HasItem(0, LoungeState.Cassette)
            || !wrongTrack.RemoveTape(1) || !wrongTrack.HasItem(1, LoungeState.Cassette)) return "manual eject";

        var lounge = new LoungeState();
        if (lounge.TakeTape(0)) return "hidden cassette";
        lounge.PanelOpen = true;
        if (!lounge.TakeTape(0) || lounge.TakeTape(1) || !lounge.OpenDrawer() || !lounge.InsertTape(0)) return "tape ownership";
        lounge.Restore(lounge.Snapshot() with { TapeTrack = 25 });
        if (!lounge.TurnOn() || lounge.Advance(3.9) || !lounge.TurnOff() || lounge.Advance(10)
            || lounge.LeftWindowBroken || lounge.TakeKey(0) || !lounge.TurnOn()) return "interrupted playback";
        if (lounge.Advance(3.9) || lounge.LeftWindowBroken) return "early window";
        if (!lounge.Advance(.1) || !lounge.LeftWindowBroken || lounge.RightWindowBroken) return "first window";
        if (!lounge.Advance(1) || !lounge.RightWindowBroken || lounge.ChandelierBroken) return "second window";
        if (!lounge.Advance(1) || !lounge.ChandelierBroken || !lounge.TakeKey(2) || lounge.TakeKey(1)) return "key reveal";
        if (!lounge.HasItem(2, LoungeState.RustyKey) || lounge.HasItem(1, LoungeState.RustyKey)) return "key owner";
        var restoredLounge = new LoungeState();
        restoredLounge.Restore(lounge.Snapshot());
        if (!restoredLounge.HasItem(2, LoungeState.RustyKey) || !restoredLounge.PlayingCall) return "lounge restore";

        var prison = new PrisonState();
        if (prison.UseRustyKey(0, false) || !prison.PushBrick()) return "locked entry";
        prison.Advance(2.9);
        if (!prison.EntryOpen || !prison.Advance(.2) || prison.EntryOpen) return "temporary brick";
        if (!prison.UseRustyKey(2, true) || !prison.EntryOpen || !prison.EntryUnlocked) return "rusty key";
        var restoredPrison = new PrisonState();
        restoredPrison.Restore(prison.Snapshot());
        if (!restoredPrison.EntryOpen || !restoredPrison.EntryUnlocked) return "door state restore";
        if (!restoredPrison.UseGlowingKey("topLock", "glowing_key") || restoredPrison.OuterOpen
            || !restoredPrison.UseGlowingKey("bottomLock", "glowing_key") || !restoredPrison.OuterOpen)
            return "independent padlocks";
        restoredPrison.ClosePadlock("topLock");
        if (restoredPrison.OuterOpen || restoredPrison.TopLockOpen || !restoredPrison.BottomLockOpen || restoredPrison.OpenOuter()) return "padlock relock";
        if (restoredPrison.OpenInner() || !restoredPrison.TakeBadge(1) || restoredPrison.TakeBadge(0)
            || restoredPrison.ReadBadge(1) != "badgeRead") return "inner door or badge";
        return "";
    }

    // Simulate the stair trigger and Ed's schedule independently of frame rate.
    private string CheckExteriorClock()
    {
        var mail = new YardMailbox();
        mail.FirstStairs();
        if (mail.Advance(304, YardMailbox.Fence, true, false) != 0 || mail.ParcelVisible) return "early";
        mail.FirstStairs();
        if (mail.Advance(1, YardMailbox.Garden, true, false) != 0 || mail.ParcelVisible) return "garden";
        if (mail.Advance(5, YardMailbox.Bedroom, true, false) != 0 || mail.ParcelVisible) return "bedroom";
        if (mail.Advance(5, YardMailbox.Fence, false, false) != 0 || mail.ParcelVisible) return "absent";
        if (mail.Advance(4, YardMailbox.Fence, true, false) != 0 || mail.ParcelVisible) return "retry";
        if (mail.Advance(1, YardMailbox.Fence, true, false) != 1 || !mail.ParcelVisible) return "delivery";
        if (mail.Advance(8, YardMailbox.Fence, true, true) != 0 || mail.EdEnRoute) return "busy";
        if (mail.Advance(8, YardMailbox.Fence, false, false) != 0 || mail.EdEnRoute) return "away";
        if (mail.Advance(8, YardMailbox.Fence, true, false) != 1 || !mail.EdEnRoute) return "reaction";
        mail.EndVisit();
        mail.FirstStairs();
        if (mail.Advance(610, YardMailbox.Fence, true, false) != 0 || mail.EdEnRoute || !mail.ParcelVisible)
            return "duplicate";
        return "";
    }

    private void PrepareDelivery()
    {
        _entrance.Mail.FirstStairs();
        _entrance.Mail.Advance(305, YardMailbox.Fence, true, false);
        RefreshYard();
    }

    private bool EdCollected() => _entrance.Mail.ParcelOwner == YardMailbox.Ed;

    private double RouteTime() => _entrance.Mail.Journey?.Travel ?? -1;

    // Five independent visits. Only the time before contact is simulated.
    private void PrepareFollow(int step)
    {
        var mail = _entrance.Mail;
        mail.EndVisit();
        mail.Ring(true, false);
        mail.Advance(3, YardMailbox.Garden, false, true);
        mail.SkipInterior();
        // Cut to the stairs near the top, then follow Ed onto the landing.
        double contact = step switch { 1 => 2.25, 2 => 12.25, 3 => 24.25, 4 => 36, _ => 0 };
        mail.Advance(contact, YardMailbox.Garden, false, true);
        mail.Ring(false, true);
    }

    private void FinishFollow()
    {
        _entrance.Mail.EndVisit();
        ShowInterior();
    }

    // The camera consumes menu shortcuts. Exercise the same reset as Options.
    private void RestartDuringFollow() => ReplaceGame(null, new());

    private bool FreshBell() => !_interior.Visible && _entrance.Mail.Journey == null
        && !_entrance.Mail.Snapshot().HeardBefore && _touchIndex == -1;

    private string LastIntent()
    {
        var turns = _dialogues.Memory.Recent("weird_ed", _team[_active], 1);
        return turns.Length == 0 ? "" : turns[0].ReplyId;
    }

    private void DisconnectTestModel() => _settings!.Endpoint = "http://127.0.0.1:1/v1/chat/completions";

    private void ConfigureTestModel(bool enabled = true)
    {
        _settings = new() { UseAi = enabled };
    }
}
