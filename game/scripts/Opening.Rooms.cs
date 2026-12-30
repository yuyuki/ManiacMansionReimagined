#nullable enable
using System;
using System.Linq;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private RoomView _lounge = null!;
    private RoomView _basement = null!;
    private LoungeLayer _loungeLayer = null!;
    private PrisonLayer _prisonLayer = null!;
    private BasementLayer _basementLayer = null!;
    private readonly LoungeState _loungeState = new();
    private readonly PrisonState _prisonState = new();

    private string[] RoomChoices(RoomView room, string id)
    {
        string[] choices = room == _lounge ? id switch
        {
            "loungeDoor" => _hallState.Lounge ? ["enter", "close", "inspect"] : ["open", "inspect"],
            "cassette" => ["take", "inspect"],
            "cassettePlayer" => _loungeState.PlayerOn ? ["turnOff", "inspect"]
                : _loungeState.TapeInserted ? ["changeTrack", "turnOn", "inspect"] : ["inspect"],
            "leftWindow" or "rightWindow" or "chandelier" or "rustyKey" or "couch" or "painting" =>
                id == "rustyKey" ? ["take", "inspect"] : ["inspect"],
            _ => ["inspect"]
        } : room == _dungeon ? id switch
        {
            "entryDoor" => _prisonState.EntryOpen ? ["enter", "close", "inspect"]
                : _prisonState.EntryUnlocked ? ["open", "inspect"] : ["open", "inspect"],
            "outerDoor" => _prisonState.OuterOpen ? ["close", "inspect"] : ["open", "inspect"],
            "topLock" => _prisonState.TopLockOpen ? ["close", "inspect"] : ["unlock", "inspect"],
            "bottomLock" => _prisonState.BottomLockOpen ? ["close", "inspect"] : ["unlock", "inspect"],
            "innerDoor" => _prisonState.InnerOpen ? ["close", "inspect"] : ["open", "inspect"],
            "badge" => ["take", "inspect"],
            "brick" => ["push", "inspect"],
            "skeleton" => ["inspect"],
            "leftWindow" or "rightWindow" or "candleHolder" => ["inspect"],
            _ => ["inspect"]
        } : id switch
        {
            "entryDoor" => _prisonState.EntryOpen ? ["enter", "close", "inspect"]
                : _prisonState.EntryUnlocked ? ["open", "inspect"] : ["open", "inspect"],
            "stairs" => ["climb", "inspect"],
            "fuseBox" => ["inspect"],
            _ => ["inspect"]
        };

        if (_selectedItem != null && (id is "cassettePlayer" or "entryDoor" or "topLock" or "bottomLock" or "innerDoor"))
            choices = ["use", .. choices.Where(verb => verb != "use")];
        return choices;
    }

    private void RefreshLounge() => _loungeLayer?.Refresh(_loungeState);

    private void RefreshPrison()
    {
        _prisonLayer?.Refresh(_prisonState);
        _basementLayer?.Refresh(_prisonState);
    }

    private void AdvanceRoomPuzzle(double delta)
    {
        if (_loungeState.Advance(delta))
        {
            RefreshLounge();
            UpdateMansionMusic();
        }
        if (_prisonState.Advance(delta)) RefreshPrison();
        if (!_loungeState.PlayingCall)
            GetNode<AudioStreamPlayer>("CassetteCall").Stop();
    }

    private void WalkRoom(RoomView room, Vector2 feet, Action? arrived)
    {
        if (_party[_active].TryMoveInRoom(feet)) _arrival = arrived;
        else Say(_party[_active], TextFor("yard.unavailable"));
    }

    private void CrossLoungeDoor(bool fromHall)
    {
        _hallState = _hallState with { Lounge = true };
        RefreshHall();
        if (fromHall)
        {
            MoveThrough(_lounge, LoungeLayer.HallLanding, Orientation.Right);
            return;
        }
        MoveThrough(_hall, HallLayer.LoungeLanding, Orientation.Left);
    }

    private void EnterBasement()
    {
        if (!_prisonState.EntryOpen)
        {
            Say(_party[_active], TextFor("dungeon.doorLocked"));
            return;
        }
        MoveThrough(_basement, new(150, 780), Orientation.Left);
    }

    private void EnterPrison()
    {
        if (!_prisonState.EntryOpen)
        {
            Say(_party[_active], TextFor("basement.doorLocked"));
            return;
        }
        MoveThrough(_dungeon, JailPosition(_active), Orientation.Right);
    }

    private Tween? _roomMotion;
    private YardGesture? _roomGesture;

    private void CancelRoomGesture()
    {
        _roomMotion?.Kill();
        _roomMotion = null;
        _roomGesture?.End();
        _roomGesture = null;
    }

    private void ReachProp(YardDetails target, Func<bool> apply, Action refresh, Action<string> reply, string success)
    {
        var actor = _party[_active];
        WalkRoom(CurrentRoom, target.Feet, () =>
        {
            var gesture = _roomGesture = YardGesture.Begin(actor, target.Contact - actor.Position);
            if (gesture == null) FaceTarget(actor, target.Contact.X);
            _playing = true;
            bool changed = false;
            var motion = _roomMotion = actor.CreateTween();
            motion.SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
            void Pose(float weight) => gesture?.Pose(weight, Vector2.Zero);
            motion.TweenMethod(Callable.From<float>(Pose), 0f, 1f, .38);
            motion.TweenCallback(Callable.From(() =>
            {
                changed = apply();
                if (changed) refresh();
            }));
            motion.TweenInterval(.11);
            motion.TweenMethod(Callable.From<float>(Pose), 1f, 0f, .32);
            motion.TweenCallback(Callable.From(() =>
            {
                _roomMotion = null;
                CancelRoomGesture();
                _playing = false;
                reply(changed ? success : "noEffect");
            }));
        });
    }

    private void ChooseRoom(YardDetails target, string verb)
    {
        var actor = _party[_active];
        var room = CurrentRoom;
        string prefix = room == _lounge ? "lounge" : room == _basement ? "basement" : "dungeon";
        string id = target.Id;
        void Reply(string key) => Say(actor, TextFor($"{prefix}.{key}"));

        if (verb is "inspect" or "read")
        {
            FaceTarget(actor, target.Contact.X);
            if (room == _dungeon && id == "skeleton")
                Reply(_prisonState.SkeletonLook() ? "skeletonLook" : "skeletonLookAgain");
            else if (room == _dungeon && id == "badge" && _prisonState.ReadBadge(_active) is { } badgeLine)
                Reply(badgeLine);
            else Reply(id switch
            {
                "entryDoor" when room == _dungeon && _prisonState.EntryOpen => "doorOpen",
                "entryDoor" when room == _basement && _prisonState.EntryOpen => "doorOpen",
                "outerDoor" when _prisonState.OuterOpen => "outerOpen",
                "topLock" when _prisonState.TopLockOpen => "lockOpen",
                "bottomLock" when _prisonState.BottomLockOpen => "lockOpen",
                "innerDoor" when _prisonState.InnerOpen => "innerOpen",
                "cassettePlayer" when _loungeState.PlayerOn => "playerOn",
                "cassettePlayer" when _loungeState.TapeInserted => "playerLoaded",
                "cassettePlayer" => "playerOff",
                _ => $"{id}Look"
            });
            return;
        }

        if (room == _lounge && id == "loungeDoor")
        {
            WalkRoom(room, target.Feet, () =>
            {
                if (verb == "open") _hallState = _hallState with { Lounge = true };
                else if (verb == "close") _hallState = _hallState with { Lounge = false };
                else if (verb == "enter" && _hallState.Lounge) { CrossLoungeDoor(false); return; }
                else { Reply("doorClosed"); return; }
                RefreshHall();
                Reply(verb == "open" ? "doorOpen" : "doorClosed");
            });
            return;
        }

        if (room == _lounge && id == "cassette")
        {
            ReachProp(target, () => _loungeState.TakeTape(_active), RefreshLounge, Reply, "tapeTaken");
            return;
        }

        if (room == _lounge && id == "rustyKey")
        {
            ReachProp(target, () => _loungeState.TakeKey(_active), RefreshLounge, Reply, "keyTaken");
            return;
        }

        if (room == _lounge && id == "cassettePlayer")
        {
            var item = _selectedItem;
            if (verb == "use")
            {
                _selectedItem = null;
                if (item == LoungeState.Cassette && _loungeState.InsertTape(_active))
                {
                    RefreshLounge();
                    Reply("tapeInserted");
                }
                else Reply("wrongItem");
            }
            else if (verb == "turnOn")
            {
                if (_loungeState.TurnOn())
                {
                    if (_loungeState.PlayingCall) GetNode<AudioStreamPlayer>("CassetteCall").Play();
                    else GetNode<AudioStreamPlayer>("CassetteOther").Play();
                    UpdateMansionMusic();
                    RefreshLounge();
                    Reply("playerOn");
                }
                else Reply("playerNeedsTape");
            }
            else if (verb == "turnOff")
            {
                _loungeState.TurnOff();
                GetNode<AudioStreamPlayer>("CassetteCall").Stop();
                GetNode<AudioStreamPlayer>("CassetteOther").Stop();
                UpdateMansionMusic();
                RefreshLounge();
                Reply("playerOff");
            }
            else if (verb == "changeTrack")
            {
                int track = _loungeState.TapeTrack == 25 ? 44 : 25;
                if (_loungeState.SelectTrack(_active, track))
                    Reply(track == 25 ? "trackCallSelected" : "trackOtherSelected");
                else Reply("playerNeedsTape");
            }
            return;
        }

        if ((room == _dungeon || room == _basement) && id == "entryDoor")
        {
            if (verb == "use")
            {
                var item = _selectedItem;
                _selectedItem = null;
                bool hasKey = item == LoungeState.RustyKey && _loungeState.HasItem(_active, LoungeState.RustyKey);
                if (_prisonState.UseRustyKey(_active, hasKey))
                {
                    RefreshPrison();
                    Reply("doorUnlocked");
                }
                else Reply(item == null ? "selectKey" : "wrongItem");
            }
            else if (verb == "enter")
            {
                WalkRoom(room, target.Feet, room == _dungeon ? EnterBasement : EnterPrison);
            }
            else if (verb == "open")
            {
                WalkRoom(room, target.Feet, () =>
                {
                    if (_prisonState.OpenEntry()) { RefreshPrison(); Reply("doorOpen"); }
                    else Reply("doorLocked");
                });
            }
            else if (verb == "close")
            {
                _prisonState.CloseEntry();
                RefreshPrison();
                Reply("doorClosed");
            }
            return;
        }

        if (room == _dungeon && id == "brick")
        {
            ReachProp(target, _prisonState.PushBrick, RefreshPrison, Reply, "brickPushed");
            return;
        }

        if (room == _dungeon && id == "outerDoor")
        {
            if (verb == "open")
            {
                if (_prisonState.OpenOuter()) { RefreshPrison(); Reply("outerOpen"); }
                else Reply("outerLocked");
            }
            else if (verb == "close") { _prisonState.CloseOuter(); RefreshPrison(); Reply("outerClosed"); }
            return;
        }

        if (room == _dungeon && (id is "topLock" or "bottomLock"))
        {
            var item = _selectedItem;
            if (verb == "use")
            {
                _selectedItem = null;
                if (_prisonState.UseGlowingKey(id, item)) { RefreshPrison(); Reply("lockOpened"); }
                else Reply("wrongItem");
            }
            else if (verb == "unlock") Reply("selectKey");
            else if (verb == "close") { _prisonState.ClosePadlock(id); RefreshPrison(); Reply("lockClosed"); }
            return;
        }

        if (room == _dungeon && id == "innerDoor")
        {
            if (verb == "use" || verb == "open") Reply("combinationRequired");
            else if (verb == "close") { _prisonState.CloseInner(); RefreshPrison(); Reply("innerClosed"); }
            return;
        }

        if (room == _dungeon && id == "badge")
        {
            ReachProp(target, () => _prisonState.TakeBadge(_active), RefreshPrison, Reply, "badgeTaken");
            return;
        }

        if (room == _basement && id == "stairs")
        {
            // Stairs 121 lead to door 36. Only the descent requires the gargoyle.
            if (verb == "climb")
                WalkRoom(room, target.Feet, () =>
                {
                    _hallLayer.SwingFromInside();
                    MoveThrough(_hall, HallLayer.BasementLanding, Orientation.Front);
                });
            else Reply("stairsLook");
            return;
        }

        Reply("noEffect");
    }
}
