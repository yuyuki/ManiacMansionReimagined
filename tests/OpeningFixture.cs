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
