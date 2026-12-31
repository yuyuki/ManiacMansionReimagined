#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private RoomView _hall = null!;
    private HallLayer _hallLayer = null!;
    private RoomView _kitchen = null!;
    private KitchenLayer _kitchenLayer = null!;
    private readonly KitchenState _kitchenState = new();
    private RoomView CurrentRoom => _library.Visible ? _library : _lounge.Visible ? _lounge : _basement.Visible ? _basement : _dungeon.Visible ? _dungeon
        : _kitchen.Visible ? _kitchen : _hall.Visible ? _hall : _fence.Visible ? _fence : _yard;
    private static readonly Vector2 HallLanding = new(228, 767);
    private static readonly Vector2 KitchenThreshold = new(127, 661);
    internal static readonly Vector2 KitchenLanding = new(207, KitchenThreshold.Y);
    private sealed record HallState(bool Kitchen = false, bool Lounge = false, int? Holder = null, bool Library = false);
    private HallState _hallState = new();

    private void RefreshHall()
    {
        _libraryLayer?.SetDoor(_hallState.Library);
        _loungeLayer?.SetDoors(_hallState.Lounge, _hallState.Library);
        _hallLayer.Refresh(_entrance.DoorOpen, _hallState.Kitchen, _hallState.Lounge, _hallState.Holder.HasValue);
        _kitchenLayer?.Refresh(_kitchenState, _hallState.Kitchen);
    }

    private void CrossThreshold()
    {
        _exiting = false;
        if (!_entrance.DoorOpen)
        {
            Say(_party[_active], TextFor("yard.locked"));
            return;
        }
        if (_yard.Visible)
            MoveThrough(_hall, HallLanding, Orientation.Right);
        else
        {
            var map = _yard.Projection();
            MoveThrough(_yard, new(map.ProjectX(801), map.ProjectY(625)), Orientation.Front);
        }
    }

    private bool OpenInHall(string id) => id switch
    {
        "front" => _entrance.DoorOpen,
        "kitchen" => _hallState.Kitchen,
        "lounge" => _hallState.Lounge,
        "basement" => _hallState.Holder.HasValue,
        _ => false
    };

    private string[] HallChoices(string id) => id switch
    {
        "front" when _entrance.DoorOpen => ["leave", "close", "inspect"],
        "front" => ["open", "inspect"],
        "kitchen" or "lounge" when OpenInHall(id) => ["enter", "close", "inspect"],
        "kitchen" or "lounge" => ["open", "inspect"],
        "basement" => [OpenInHall(id) ? "enter" : "open", "inspect"],
        "stairs" => ["climb", "inspect"],
        "clock" => ["read", "inspect"],
        "gargoyle" when _hallState.Holder == _active => ["release", "inspect"],
        "gargoyle" => ["push", "pull", "inspect"],
        _ => ["inspect"]
    };

    private string HallDefault(string id) => id == "gargoyle" && _hallState.Holder != _active
        ? "inspect" : HallChoices(id)[0];

    private YardGesture? _grip;

    private void HoldStatue(int slot)
    {
        var actor = _party[slot];
        _grip = YardGesture.Begin(actor, new Vector2(649, 492) - actor.Position);
        if (_grip == null)
        {
            _hallState = _hallState with { Holder = null };
            Say(actor, TextFor("yard.unavailable"));
        }
        else
        {
            _grip.Pose(1, Vector2.Zero);
            _hallState = _hallState with { Holder = slot };
        }
        RefreshHall();
    }

    private void ReleaseStatue()
    {
        _grip?.End();
        _grip = null;
        _hallState = _hallState with { Holder = null };
        RefreshHall();
    }

    private void WalkHall(Vector2 feet, Action? arrived)
    {
        if (_hallState.Holder == _active) ReleaseStatue();
        if (_party[_active].TryMoveInRoom(feet)) _arrival = arrived;
    }

    private void CrossKitchenDoor(bool fromHall)
    {
        _hallState = _hallState with { Kitchen = true };
        RefreshHall();
        _doorReady = () => _hallLayer.KitchenReady && _kitchenLayer.HallReady;
        _arrival = () =>
        {
            if (fromHall)
                WalkHall(new(482, 641), () =>
                {
                    MoveThrough(_kitchen, KitchenThreshold, Orientation.Right);
                    WalkKitchen(KitchenLanding, null);
                });
            else
                WalkKitchen(KitchenThreshold, () =>
                {
                    MoveThrough(_hall, new(482, 641), Orientation.Front);
                    WalkHall(new(482, 735), null);
                });
        };
    }

    private void WalkKitchen(Vector2 feet, Action? arrived)
    {
        if (_party[_active].TryMoveInRoom(feet)) _arrival = arrived;
        else Say(_party[_active], TextFor("yard.unavailable"));
    }

    private void ChooseHall(YardDetails target, string verb)
    {
        var actor = _party[_active];
        string id = target.Id;
        void Reply(string key) => Say(actor, TextFor($"yard.{key}"));
        if (verb is "inspect" or "read")
        {
            if (_hallState.Holder != _active) FaceTarget(actor, target.Contact.X);
            if (id == "clock")
                Say(actor, TextFor("yard.time").Replace("{time}", DateTime.Now.ToString("HH:mm")));
            else Reply(id == "basement" && OpenInHall(id) ? "basementOpen" : $"{id}.look");
            return;
        }
        if (verb == "release")
        {
            ReleaseStatue();
            Reply("released");
            return;
        }
        if (id == "gargoyle" && _hallState.Holder.HasValue)
        {
            Reply("held");
            return;
        }
        if (verb == "leave")
        {
            WalkHall(target.Feet, CrossThreshold);
            _exiting = _arrival != null;
            return;
        }
        WalkHall(target.Feet, () =>
        {
            FaceTarget(actor, target.Contact.X);
            bool open = verb == "open";
            switch (id)
            {
                case "stairs":
                    _entrance.Mail.FirstStairs();
                    Reply("later");
                    return;
                case "front":
                    _entrance.SetFromInside(open);
                    RefreshYard();
                    return;
                case "gargoyle":
                    HoldStatue(_active);
                    if (_grip != null) Reply("holding");
                    return;
                case "basement" when !OpenInHall(id):
                    Reply("basement.look");
                    return;
                case "basement" when verb == "enter":
                    MoveThrough(_basement, BasementLayer.StairLanding, Orientation.Front);
                    return;
                case "kitchen" when verb != "enter":
                    _hallState = _hallState with { Kitchen = open };
                    break;
                case "kitchen" when verb == "enter":
                    CrossKitchenDoor(true);
                    return;
                case "lounge" when verb != "enter":
                    _hallState = _hallState with { Lounge = open };
                    break;
                case "lounge" when verb == "enter":
                    CrossLoungeDoor(fromHall: true);
                    return;
                default:
                    Reply("later");
                    return;
            }
            RefreshHall();
        });
    }
}
