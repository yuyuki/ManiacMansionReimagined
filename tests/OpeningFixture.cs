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
        string interactions = CheckLoungeAndLibrary();
        if (interactions.Length > 0) return interactions;
        var reaction = CheckChandelierAfterSwitch();
        if (reaction.Length > 0) return reaction;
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

    private string CheckChandelierAfterSwitch()
    {
        Place(_party[0], _lounge, new(760, 790), Animations.Orientation.Front);
        _loungeState.PanelOpen = true;
        if (!_loungeState.TakeTape(0) || !_loungeState.OpenDrawer() || !_loungeState.InsertTape(0))
            return "reaction tape setup";
        _loungeState.Restore(_loungeState.Snapshot() with { TapeTrack = 25 });
        if (!_loungeState.TurnOn()) return "reaction playback";
        AdvanceRoomPuzzle(6.5);
        Activate(1);
        if (_lounge.Visible || _speaker != null) return "inactive lounge before reaction";
        AdvanceRoomPuzzle(.51);
        if (_speaker != _party[0] || !_speech.Text.Contains(TextFor("lounge.closeCall"))
            || _glass.Playing || _crash.Playing) return "offscreen chandelier reaction";
        Silence();
        AdvanceRoomPuzzle(1);
        if (_speaker != null) return "repeated offscreen reaction";
        return "";
    }

    // Fixture-only setup. Use the same batteries, ownership and expiry as normal play.
    private bool LightLibraryTorch()
    {
        _kitchenState.Contact("flashlight", "take", _active);
        _kitchenState.Contact("batteries", "take", _active);
        return _kitchenState.Use("flashlight", "batteries", _active, _team[_active]) == "flashlightReady"
            && _kitchenState.Contact("flashlight", "turnOn", _active);
    }

    private void DrainLibraryTorch() => _kitchenState.Advance(60);

    private bool SwitchLibraryTorch(bool on) => _kitchenState.Contact("flashlight", on ? "turnOn" : "turnOff", _active);

    private static string CheckLoungeAndLibrary()
    {
        var state = new LoungeState();
        var original = state.Snapshot();
        if (state.RadioOpen || state.RadioOn || !state.TubeInstalled || state.LibraryLit(false)
            || state.PhoneRepaired || state.TurnOn()) return "initial lounge";
        if (!state.SetRadioPower(true) || !state.OpenRadio() || state.RadioOn
            || state.TakeTube(0, "dave") || state.TakeTube(1, "jeff")
            || !state.TakeTube(2, "bernard") || state.TakeTube(2, "bernard")
            || state.SetRadioPower(true) || state.RadioOpen || state.RadioOn) return "radio interlock";
        var restored = new LoungeState();
        restored.Restore(state.Snapshot());
        if (restored.TubeInstalled || !restored.HasItem(2, LoungeState.Tube) || !restored.OpenRadio()
            || restored.InstallTube(0, LoungeState.Tube) || restored.InstallTube(2, LoungeState.Cassette)
            || !restored.InstallTube(2, LoungeState.Tube) || restored.InstallTube(2, LoungeState.Tube)
            || !restored.SetRadioPower(true) || !restored.SetRadioPower(false)) return "radio restore";
        if (restored.RepairPhone(1, "bernard", null) != "needTools"
            || restored.RepairPhone(2, "jeff", LoungeState.Tools) != "needTools") return "phone lacks tools";
        foreach (var character in new[] { "bernard", "jeff" })
        {
            var phone = new LoungeState();
            phone.Restore(original with { Bags = [[LoungeState.Tools], [LoungeState.Tools], []] });
            if (phone.RepairPhone(0, "dave", LoungeState.Tools) != "phoneRefused" || phone.PhoneRepaired
                || !phone.HasItem(0, LoungeState.Tools) || phone.HasItem(1, LoungeState.Tools)) return "unskilled repair";
            phone.Restore(original with { Bags = [[], [LoungeState.Tools], []] });
            if (phone.RepairPhone(1, character, LoungeState.Tools) != "phoneRepaired"
                || phone.RepairPhone(1, character, LoungeState.Tools) != "phoneAlreadyFixed"
                || !phone.HasItem(1, LoungeState.Tools) || phone.HasItem(0, LoungeState.Tools)) return "phone skills and owner";
            restored.Restore(phone.Snapshot());
            if (!restored.PhoneRepaired || !restored.HasItem(1, LoungeState.Tools)) return "phone saved";
        }
        state.LeftLampOn = true;
        state.RightLampOn = true;
        state.LeftLampOn = false;
        if (!state.LibraryLit(false)) return "second lamp";
        restored.Restore(state.Snapshot());
        restored.RightLampOn = false;
        if (restored.LibraryLit(false) || !restored.LibraryLit(true) || restored.LeftLampOn)
            return "temporary light";
        restored.Restore(original);
        if (restored.RadioOn || restored.RadioOpen || !restored.TubeInstalled
            || restored.PhoneRepaired || restored.LibraryLit(false)) return "legacy lounge defaults";

        var tape = new LoungeState { PanelOpen = true };
        if (!tape.TakeTape(0) || !tape.OpenDrawer() || !tape.InsertTape(0)) return "load test tape";
        tape.Restore(tape.Snapshot() with { TapeTrack = 25 });
        if (!tape.TurnOn() || !tape.Advance(4.5) || tape.RightWindowBroken || !tape.TurnOff()
            || !tape.TurnOn() || tape.Advance(4.5) || !tape.Advance(1.5) || !tape.TurnOff()
            || tape.Advance(1)) return "partial damage and replay";
        if (!tape.TurnOn() || tape.Advance(6.99) || !tape.Advance(.02)) return "one reaction at seven seconds";
        restored.Restore(tape.Snapshot());
        if (restored.Advance(1)) return "duplicate reaction on restore";
#if DEBUG
        restored.GrantTestItem(1, LoungeState.Cassette, 44);
        if (restored.TapeTrack != 44 || restored.PlayerOn || restored.TapeInserted || restored.TapeAvailable
            || !restored.HasItem(1, LoungeState.Cassette)) return "debug tape replacement";
#endif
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
