using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined;

// Included only by tests/Dialogue.targets. Simulate the missing interior stairs trigger.
public partial class Opening
{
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
