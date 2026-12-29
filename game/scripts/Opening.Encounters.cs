#nullable enable
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private RoomView _dungeon = null!;
    private CharacterView? _edna, _pursuer;
    // null until the first entry into the mansion, zero after Edna leaves.
    private double? _ednaSeconds;
    private double _pursuitDelay;
    private Vector2 _lastTarget;

    private static Vector2 JailPosition(int slot) => new(570 + 190 * slot, 820);

    private void GiveEdParcel()
    {
        if (!_entrance.Mail.GiveParcel(_active)) return;
        _revision++;
        _signWarning = false;
        _visitPhase = VisitPhase.Dismissing;
        _selectedItem = null;
        RefreshYard();
        Say(_ed!, TextFor("kitchen.thanks"));
    }

    private void StartEdna(double remaining)
    {
        _ednaSeconds = remaining;
        _edna = CreateVisitor("nurse_edna");
        _kitchen.GetNode<Node2D>("Party").AddChild(_edna);
        Place(_edna, _kitchen, new(1130, 705), Orientation.Back);
        // Script 147 opens the fridge without arming the player's cheese event.
        _kitchenState.SetFridgeForEdna(true);
        RefreshKitchen();
    }

    private void DismissEdna()
    {
        _ednaSeconds = 0;
        _edna!.QueueFree();
        _edna = null;
        _kitchenState.SetFridgeForEdna(false);
        RefreshKitchen();
    }

    private void AdvanceEncounters(double delta)
    {
        if (_pursuer != null)
        {
            AdvancePursuit(delta);
            return;
        }
        if (_edna != null)
        {
            _ednaSeconds -= delta;
            if (_ednaSeconds <= 0) DismissEdna();
            // The original uses horizontal camera scroll. Here the entire kitchen fits.
            else if (_kitchen.Visible && CanInteract && _party[_active].Position.X >= 580)
            {
                _kitchenState.SetFridgeForEdna(false);
                RefreshKitchen();
                BeginPursuit(_edna, "hungryKid");
            }
            return;
        }
        AdvanceCheeseVisit();
    }

    private CharacterView? _hallEd;
    private bool _forcedCapture;
    private float _descentTime;

    private bool InterceptHall(YardMailbox.Trip trip)
    {
        int slot = _hall.IsAncestorOf(_party[_active]) ? _active
            : _party.FindIndex(actor => _hall.IsAncestorOf(actor));
        if (slot < 0) return false;

        // Script 86 stops the trip before the front door opens. Drop any
        // follow camera before switching to the interactive hall.
        _entrance.Mail.EndVisit();
        ShowInterior();
        _modal.Hide();
        _hover.Hide();
        bool offscreen = slot != _active;
        if (offscreen)
        {
            _exiting = false;
            CancelCommand();
            Activate(slot);
        }
        _forcedCapture = offscreen;
        _hallEd = CreateEd();
        _hall.GetNode<Node2D>("Party").AddChild(_hallEd);
        _pursuer = _hallEd;
        _descentTime = (float)trip.RoomTime;
        _hallEd.InitializeStationary(Orientation.Front);
        _hallEd.PlayClip("walk", Orientation.Front, AnimationPriority.Cinematic, ClipFallback.SafeIdle);
        return true;
    }

    private bool DescendIntoHall(CharacterView visitor, double delta)
    {
        if (_descentTime < 0) return false;
        if (_descentTime < HallDescentSeconds)
        {
            float t = _descentTime / HallDescentSeconds;
            var player = visitor.Rig!.GetNode<AnimationPlayer>("AnimationPlayer");
            player.SpeedScale = 0;
            visitor.Scale = Vector2.One * _hall.ActorScale * (.7f + .3f * t);
            SampleStairs(visitor, player, 1040 / RoomStretch, 1000 / RoomStretch, HallSteps, t, 110 / RoomStretch);
            _descentTime += (float)delta;
            return true;
        }

        // A kid can also enter after Ed has reached the foot of the stairs.
        float walk = Mathf.Clamp((_descentTime - HallDescentSeconds) / 3.85f, 0, 1);
        var feet = new Vector2(1000 / RoomStretch, 661).Lerp(new(193 / RoomStretch, 745), walk);
        _descentTime = -1;
        Place(visitor, _hall, feet, Orientation.Front);
        BeginPursuit(visitor, "intruder");
        return true;
    }

    private void BeginPursuit(CharacterView visitor, string line)
    {
        _pursuer = visitor;
        _pursuitDelay = 1.4;
        _lastTarget = Vector2.Inf;
        Face(visitor, visitor.Position.X > _party[_active].Position.X ? Orientation.Left : Orientation.Right);
        Say(visitor, TextFor($"kitchen.{line}"));
    }

    private void AdvancePursuit(double delta)
    {
        var visitor = _pursuer!;
        var target = _party[_active];
        bool hall = visitor == _hallEd;
        bool escaped = !(hall ? _hall : _kitchen).IsAncestorOf(target);
        if (!escaped && hall && DescendIntoHall(visitor, delta)) return;
        if (!escaped)
        {
            _pursuitDelay -= delta;
            if (_pursuitDelay > 0) return;
            if (_speaker == visitor) Silence();
            if (visitor.Position.DistanceTo(target.Position) > 65)
            {
                if (!visitor.IsMoving || _lastTarget.DistanceTo(target.Position) > 45)
                {
                    _lastTarget = target.Position;
                    visitor.TryMoveInRoom(_lastTarget);
                }
                return;
            }
        }

        bool nurse = visitor == _edna;
        _pursuer = null;
        if (_speaker == visitor) Silence();
        if (hall)
        {
            _forcedCapture = false;
            visitor.QueueFree();
            _hallEd = null;
        }
        else if (nurse) DismissEdna();
        else
        {
            // Script 86 interrupts the fridge visit when Ed detects an intruder.
            _kitchenState.InterruptCheeseVisit();
            EndCheeseVisit();
        }
        if (escaped) return;

        _modal.Hide();
        _exiting = false;
        if (_hallState.Holder == _active) ReleaseStatue();
        CancelCommand();
        MoveThrough(_dungeon, JailPosition(_active), Orientation.Front);
        NotifyGame(nurse ? "kitchen.ednaCaught" : "kitchen.edCaught", error: true);
    }
}
