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
    private RoomView _library = null!;
    private LibraryLayer _libraryLayer = null!;
    private RoomView _lounge = null!;
    private RoomView _basement = null!;
    private LoungeLayer _loungeLayer = null!;
    private PrisonLayer _prisonLayer = null!;
    private BasementLayer _basementLayer = null!;
    private readonly LoungeState _loungeState = new();
    private readonly PrisonState _prisonState = new();

    private string[] RoomChoices(RoomView room, string id)
    {
        string[] choices = room == _library || room == _lounge ? id switch
        {
            "loungeDoor" => _hallState.Lounge ? ["enter", "close", "inspect"] : ["open", "inspect"],
            "cassette" => ["take", "inspect"],
            "libraryDoor" or "returnDoor" => _hallState.Library ? ["enter", "close", "inspect"] : ["open", "inspect"],
            "panel" => [_loungeState.PanelOpen ? "pull" : "push"],
            "radio" when _loungeState.RadioOpen => ["close", "turnOn", "use", "inspect"],
            "radio" => ["open", _loungeState.RadioOn ? "turnOff" : "turnOn", "use", "inspect"],
            "tube" => ["take", "inspect"],
            "hangingKey" => ["take", "pull", "inspect"],
            "couch" => ["inspect", "push", "pull"],
            "lampLeft" => [_loungeState.LeftLampOn ? "turnOff" : "turnOn", "inspect"],
            "lampRight" => [_loungeState.RightLampOn ? "turnOff" : "turnOn", "inspect"],
            "notice" => _selectedItem == null ? ["read", "repair"] : ["repair", "read"],
            "libraryStairs" => ["climb", "repair", "inspect"],
            "phone" => ["take", "repair", "inspect"],
            "cassettePlayer" when _loungeState.PlayerOn => ["turnOff", "inspect"],
            "cassettePlayer" when _loungeState.TapeInserted => ["turnOn", "take", "inspect"],
            "cassettePlayer" when !_loungeState.DrawerOpen => ["open", "turnOn", "inspect"],
            "cassettePlayer" => _loungeState.HasItem(_active, LoungeState.Cassette)
                ? ["insert", "close", "turnOn", "inspect"] : ["close", "turnOn", "inspect"],
            "leftWindow" or "rightWindow" or "chandelier" or "rustyKey" or "painting" =>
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

        if (_selectedItem != null && ((id == "cassettePlayer" && _loungeState.DrawerOpen)
            || id is "radio" or "phone" or "libraryStairs" or "entryDoor" or "topLock" or "bottomLock" or "innerDoor"))
            choices = ["use", .. choices.Where(verb => verb is not ("use" or "insert" or "repair"))];
        return choices;
    }

    private void RefreshLounge()
    {
        _loungeLayer?.Refresh(_loungeState);
        bool hadTorch = _libraryTorchOn;
        _libraryTorchOn = LibraryTorchOn;
        _libraryLayer?.Refresh(_loungeState, _libraryTorchOn);
        if (_library?.Visible != true) return;
        _hover?.Hide();
        // A wheel opened before the batteries ran out must not act on a hidden prop.
        if (hadTorch && !_libraryTorchOn && _wheel?.IsVisibleInTree() == true
            && HitTest(_library, _wheelPoint, out _) == null) _modal.Hide();
    }

    private void RefreshPrison()
    {
        _prisonLayer?.Refresh(_prisonState);
        _basementLayer?.Refresh(_prisonState);
    }

    private void SyncPlayer()
    {
        var call = GetNode<AudioStreamPlayer>("CassetteCall");
        var other = GetNode<AudioStreamPlayer>("CassetteOther");
        call.Stop();
        other.Stop();
        if (_lounge.Visible && _loungeState.PlayerOn && _loungeState.TapeTrack != 0)
            (_loungeState.PlayingCall ? call : other).Play();
        UpdateMansionMusic();
        RefreshLounge();
    }

    private void AdvanceRoomPuzzle(double delta)
    {
        double before = _loungeState.PlaybackSeconds;
        bool left = _loungeState.LeftWindowBroken;
        bool right = _loungeState.RightWindowBroken;
        bool chandelier = _loungeState.ChandelierBroken;
        if (_loungeState.Advance(delta))
        {
            if (_lounge.Visible)
            {
                if (!left && _loungeState.LeftWindowBroken) _glass.Play();
                if (!right && _loungeState.RightWindowBroken) _glass.Play();
                if (!chandelier && _loungeState.ChandelierBroken) _crash.Play();
            }
            if (before < 7 && _loungeState.PlaybackSeconds >= 7) ReactToChandelier();
            RefreshLounge();
            UpdateMansionMusic();
        }
        if (_prisonState.Advance(delta)) RefreshPrison();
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
        _doorReady = () => _hallLayer.LoungeReady && _loungeLayer.HallReady;
        if (fromHall)
            _arrival = () => WalkHall(HallLayer.LoungeThreshold, () =>
            {
                MoveThrough(_lounge, LoungeLayer.HallThreshold, Orientation.Right);
                WalkRoom(_lounge, LoungeLayer.HallLanding, null);
            });
        else
            _arrival = () => WalkRoom(_lounge, LoungeLayer.HallThreshold, () =>
            {
                MoveThrough(_hall, HallLayer.LoungeThreshold, Orientation.Left);
                WalkHall(HallLayer.LoungeLanding, null);
            });
    }

    private void EnterBasement()
    {
        if (!_prisonState.EntryOpen)
        {
            Say(_party[_active], TextFor("dungeon.doorLocked"));
            return;
        }
        WalkRoom(_dungeon, PrisonLayer.EntryThreshold, () =>
        {
            MoveThrough(_basement, BasementLayer.PrisonThreshold, Orientation.Right);
            WalkRoom(_basement, BasementLayer.PrisonLanding, null);
        });
    }

    private void EnterPrison()
    {
        if (!_prisonState.EntryOpen)
        {
            Say(_party[_active], TextFor("basement.doorLocked"));
            return;
        }
        WalkRoom(_basement, BasementLayer.PrisonThreshold, () =>
        {
            MoveThrough(_dungeon, PrisonLayer.EntryThreshold, Orientation.Front);
            WalkRoom(_dungeon, PrisonLayer.EntryLanding, null);
        });
    }

    private Tween? _roomMotion;
    private YardGesture? _roomGesture;
    private Sprite2D? _heldTape;
    private Sprite2D? _stairLintel;

    private void CancelRoomGesture()
    {
        _roomMotion?.Kill();
        _roomMotion = null;
        ReleaseHeldTape();
        _roomGesture?.End();
        _roomGesture = null;
        if (_stairLintel != null)
        {
            _stairLintel.QueueFree();
            _stairLintel = null;
            _exiting = false;
            _party[_active].Position = BasementLayer.StairLanding;
            _party[_active].Scale = Vector2.One * _basement.ActorScale;
        }
    }

    private void ClimbBasement()
    {
        var actor = _party[_active];
        _exiting = true;
        _hover.Hide();
        actor.PlayClip("walk", Orientation.Back, AnimationPriority.Cinematic, ClipFallback.SafeIdle);
        var player = actor.Rig!.GetNode<AnimationPlayer>("AnimationPlayer");
        player.SpeedScale = 0;
        // Paint the wall above the stairwell in front of the ascending actor.
        _stairLintel = new Sprite2D
        {
            Texture = _basement.Texture, RegionEnabled = true, Centered = false,
            RegionRect = new(1270, 0, 266, 169), Position = new(1270, 0), ZIndex = 80
        };
        _basement.AddChild(_stairLintel);
        var motion = _roomMotion = actor.CreateTween();
        const float footScale = .84f;
        void ApproachSteps(float t)
        {
            actor.Position = BasementLayer.StairLanding.Lerp(new(1418, 540), t);
            actor.Scale = Vector2.One * _basement.ActorScale * Mathf.Lerp(1, footScale, t);
            player.Seek(t * player.CurrentAnimationLength, true);
        }
        void Ascend(float t)
        {
            ReadOnlySpan<int> steps = [540, 518, 491, 464, 437, 413, 389, 366, 345, 326,
                307, 289, 271, 254, 236, 218, 202, 187, 172, 156];
            SampleStairs(actor, player, 1418, 1385, steps, t, -3);
            actor.Scale = Vector2.One * _basement.ActorScale * Mathf.Lerp(footScale, .45f, t);
        }
        motion.TweenMethod(Callable.From<float>(ApproachSteps), 0f, 1f, .65);
        motion.TweenMethod(Callable.From<float>(Ascend), 0f, 1f, 19 * .28);
        motion.TweenCallback(Callable.From(() =>
        {
            _roomMotion = null;
            _stairLintel.QueueFree();
            _stairLintel = null;
            _exiting = false;
            _hallLayer.SwingFromInside();
            MoveThrough(_hall, HallLayer.BasementLanding, Orientation.Front);
        }));
    }

    private void ReleaseHeldTape()
    {
        _heldTape?.QueueFree();
        _heldTape = null;
    }

    private void ReachProp(YardDetails target, Func<bool> apply, Action refresh, Action<string> reply, string? success = null, bool holdTape = false, Func<string>? result = null)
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
            if (holdTape && gesture != null)
            {
                _heldTape = new Sprite2D
                {
                    Name = "HeldTape", Texture = KitchenArt.Tape,
                    Scale = Vector2.One * (66f / KitchenArt.Tape.GetWidth()), ZIndex = 100
                };
                CurrentRoom.AddChild(_heldTape);
                _heldTape.GlobalPosition = gesture.GripGlobal;
            }
            void Pose(float weight)
            {
                gesture?.Pose(weight, Vector2.Zero);
                if (_heldTape != null && gesture != null) _heldTape.GlobalPosition = gesture.GripGlobal;
            }
            motion.TweenMethod(Callable.From<float>(Pose), 0f, 1f, .38);
            motion.TweenCallback(Callable.From(() =>
            {
                ReleaseHeldTape();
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
                if (!changed) reply("noEffect");
                else if (result != null) reply(result());
                else if (success != null) reply(success);
            }));
        });
    }

    private void ChooseRoom(YardDetails target, string verb)
    {
        var actor = _party[_active];
        var room = CurrentRoom;
        string prefix = room == _library || room == _lounge ? "lounge" : room == _basement ? "basement" : "dungeon";
        string id = target.Id;
        void Reply(string key) => Say(actor, TextFor($"{prefix}.{key}"));

        if ((room == _library || room == _lounge) && ChooseLocalProp(target, verb, Reply)) return;

        if (verb is "inspect" or "read")
        {
            FaceTarget(actor, target.Contact.X);
            if (room == _dungeon && id == "skeleton")
                Reply(_prisonState.SkeletonLook() ? "skeletonLook" : "skeletonLookAgain");
            else if (room == _dungeon && id == "badge" && _prisonState.ReadBadge(_active) is { } badgeLine)
                Reply(badgeLine);
            else Reply(id switch
            {
                "chandelier" when _loungeState.KeyTaken => "chandelierEmpty",
                "radio" when _loungeState.RadioOpen => _loungeState.TubeInstalled ? "tubeVisible" : "radioEmpty",
                "radio" => _loungeState.RadioOn ? "radioPlaying" : "radioLook",
                "phone" => _loungeState.PhoneRepaired ? "phoneAlreadyFixed" : "phoneBroken",
                "lampLeft" => _loungeState.LeftLampOn ? "lampOn" : "lampOff",
                "lampRight" => _loungeState.RightLampOn ? "lampOn" : "lampOff",
                "loungeDoor" => _hallState.Lounge ? "doorOpen" : "doorClosed",
                "entryDoor" when room == _dungeon && _prisonState.EntryOpen => "doorOpen",
                "entryDoor" when room == _basement && _prisonState.EntryOpen => "doorOpen",
                "outerDoor" when _prisonState.OuterOpen => "outerOpen",
                "topLock" when _prisonState.TopLockOpen => "lockOpen",
                "bottomLock" when _prisonState.BottomLockOpen => "lockOpen",
                "innerDoor" when _prisonState.InnerOpen => "innerOpen",
                "cassettePlayer" when _loungeState.PlayerOn => "playerOn",
                "cassettePlayer" when _loungeState.TapeInserted => "playerLoaded",
                "cassettePlayer" => _loungeState.DrawerOpen ? "drawerOpen" : "drawerClosed",
                "libraryDoor" or "returnDoor" or "cassette" => id,
                _ => $"{id}Look"
            });
            return;
        }

        if (room == _lounge && id == "loungeDoor")
        {
            WalkRoom(room, target.Feet, () =>
            {
                FaceTarget(actor, target.Contact.X);
                if (verb == "open") _hallState = _hallState with { Lounge = true };
                else if (verb == "close") _hallState = _hallState with { Lounge = false };
                else if (verb == "enter") { CrossLoungeDoor(false); return; }
                else { Reply("doorClosed"); return; }
                RefreshHall();
                Reply(verb == "open" ? "doorOpen" : "doorClosed");
            });
            return;
        }

        if (id is "libraryDoor" or "returnDoor")
        {
            WalkRoom(room, target.Feet, () =>
            {
                FaceTarget(actor, target.Contact.X);
                _hallState = _hallState with { Library = verb != "close" };
                RefreshHall();
                if (verb != "enter") return;
                _doorReady = () => _loungeLayer.LibraryReady && _libraryLayer.LoungeReady;
                bool fromLibrary = room == _library;
                var threshold = fromLibrary ? LibraryLayer.Threshold : LoungeLayer.LibraryThreshold;
                _arrival = () => WalkRoom(room, threshold, () =>
                {
                    if (fromLibrary)
                    {
                        MoveThrough(_lounge, LoungeLayer.LibraryThreshold, Orientation.Left);
                        WalkRoom(_lounge, LoungeLayer.LibraryLanding, null);
                    }
                    else
                    {
                        MoveThrough(_library, LibraryLayer.Threshold, Orientation.Right);
                        WalkRoom(_library, LibraryLayer.Landing, null);
                    }
                });
            });
            return;
        }

        if (room == _library && id == "panel")
        {
            if (verb != (_loungeState.PanelOpen ? "pull" : "push")) return;
            ReachProp(target, () =>
            {
                _loungeState.PanelOpen = verb == "push";
                return true;
            }, RefreshLounge, Reply);
            return;
        }

        if (room == _library && id == "cassette")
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
            if (verb == "open")
                ReachProp(target, _loungeState.OpenDrawer, RefreshLounge, Reply, "drawerOpen");
            else if (verb == "close")
                ReachProp(target, _loungeState.CloseDrawer, RefreshLounge, Reply, "drawerClosed");
            else if (verb == "take")
                ReachProp(target, () => _loungeState.RemoveTape(_active), RefreshLounge, Reply, "tapeTaken");
            else if (verb is "use" or "insert")
            {
                var item = verb == "insert" ? LoungeState.Cassette : _selectedItem;
                _selectedItem = null;
                if (item == LoungeState.Cassette && _loungeState.HasItem(_active, LoungeState.Cassette))
                    ReachProp(target, () => _loungeState.InsertTape(_active), RefreshLounge, Reply, "tapeInserted", holdTape: true);
                else Reply("wrongItem");
            }
            else if (verb is "turnOn" or "turnOff")
            {
                var controls = target with { Contact = new(303, 547) };
                if (verb == "turnOn")
                {
                    if (!_loungeState.TapeInserted) ReachProp(controls, () => true, RefreshLounge, Reply, "playerNeedsTape");
                    else ReachProp(controls, _loungeState.TurnOn, SyncPlayer, Reply,
                        _loungeState.TapeTrack == 0 ? "blankTape" : "playerOn");
                }
                else
                    ReachProp(controls, _loungeState.TurnOff, SyncPlayer, Reply, "playerOff");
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
                if (hasKey)
                    ReachProp(target, () => _prisonState.UseRustyKey(_active,
                        _loungeState.HasItem(_active, LoungeState.RustyKey)), RefreshPrison, Reply, "doorUnlocked");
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
                WalkRoom(room, target.Feet, ClimbBasement);
            else Reply("stairsLook");
            return;
        }

        Reply("noEffect");
    }
}
