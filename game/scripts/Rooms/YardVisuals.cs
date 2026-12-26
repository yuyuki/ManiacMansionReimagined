#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Characters;

namespace ManiacMansionReimagined.Rooms;

/// <summary>One action clock for the active actor and both views of the same garden.</summary>
internal sealed class YardVisuals
{
    private readonly YardLayer _yard, _fence;
    private Tween? _motion;
    private YardGesture? _gesture;
    private AnimationPlayer? _speaker;
    private Bone2D? _head;
    private float _tilt, _restRotation;
    private YardState _state;

    public YardVisuals(RoomView yard, RoomView fence)
    {
        _yard = Mount(yard);
        _fence = Mount(fence);
    }

    private static YardLayer Mount(RoomView room)
    {
        var layer = new YardLayer { Name = "YardLayer", SelfModulate = room.SelfModulate };
        room.AddChild(layer);
        room.MoveChild(layer, 0);
        void Fit()
        {
            var projection = room.Projection();
            layer.Position = new(projection.Left, projection.Top);
            layer.Scale = Vector2.One * projection.Scale;
        }
        room.Resized += Fit;
        Fit();
        return layer;
    }

    public void SetVisitDoor(float opening)
    {
        _yard.VisitDoor = _fence.VisitDoor = opening;
        Redraw();
    }

    public void Refresh(YardState state)
    {
        _state = state;
        _yard.State = _fence.State = state;
        Redraw();
    }

    public void Look(CharacterView actor, Vector2 target)
    {
        Cancel();
        if (actor.Rig?.GetNodeOrNull<Bone2D>("Skeleton/Hip/Chest/Head") is not { } head ||
            actor.Rig.GetNodeOrNull<AnimationPlayer>("AnimationPlayer") is not { } player) return;
        var delta = target - _yard.ToLocal(head.GlobalPosition);
        _tilt = Mathf.Clamp(Mathf.Atan2(delta.Y, Mathf.Abs(delta.X)), -.32f, .29f);
        _restRotation = head.Rotation;
        _head = head;
        _speaker = player;
        player.MixerApplied += Tilt;
        Tilt();
    }

    private void Tilt() => _head!.Rotation = _tilt;

    public void EndLook()
    {
        if (GodotObject.IsInstanceValid(_speaker)) _speaker!.MixerApplied -= Tilt;
        if (GodotObject.IsInstanceValid(_head)) _head!.Rotation = _restRotation;
        _speaker = null;
        _head = null;
    }

    public bool TryPlay(CharacterView actor, string verb, Vector2 contact, Action onContact, Action onFinished)
    {
        if (_motion != null || _speaker != null || !actor.IsInsideTree() ||
            verb is not ("lift" or "take" or "unlock" or "open" or "close" or "depositKey" or
                "raise" or "lower" or "turn" or "part" or "tap" or "ring" or "send" or "detach"))
            return false;
        Vector2 offset = actor.GetParent<Node2D>().ToLocal(_yard.ToGlobal(contact)) - actor.Position;
        if (YardGesture.Begin(actor, offset) is not { } gesture) return false;
        _gesture = gesture;
        _yard.Verb = _fence.Verb = verb;
        _yard.Contact = _fence.Contact = contact;
        _yard.Before = _fence.Before = _state;
        var motion = _motion = actor.CreateTween();
        void PoseMat(float weight, float phase)
        {
            var grip = YardLayer.MatPoint(contact, phase);
            gesture.FollowPoint(weight, _yard.ToGlobal(grip));
        }
        void Reach(float weight)
        {
            if (verb == "lift" && _yard.Phase >= 0) PoseMat(weight, _yard.Phase);
            else gesture.Pose(weight, Vector2.Zero);
        }
        void Follow(float phase)
        {
            if (_motion != motion) return;
            _yard.Phase = _fence.Phase = phase;
            var offset = verb switch
            {
                "tap" => new Vector2(-9 * Mathf.Sin(phase * Mathf.Pi), 0),
                "part" => new Vector2(13, 0) * Mathf.Sin(phase * Mathf.Pi),
                "take" or "detach" => new Vector2(-8, -9) * phase,
                "open" or "unlock" => new Vector2(6, contact.X < 120 ? 12 : 0) * phase,
                "close" => new Vector2(-8, 0) * phase,
                _ => Vector2.Zero
            };
            if (verb == "lift") PoseMat(1, phase);
            else gesture.Pose(1, offset);
            Redraw();
        }
        motion.SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        motion.TweenMethod(Callable.From<float>(Reach), 0f, 1f, .42);
        motion.TweenCallback(Callable.From(() =>
        {
            if (_motion != motion) return;
            Follow(0);
            onContact();
        }));
        double duration = verb switch { "tap" => .19, "lift" => .52, _ => .31 };
        motion.TweenMethod(Callable.From<float>(Follow), 0f, 1f, duration);
        motion.TweenMethod(Callable.From<float>(Reach), 1f, 0f, .36);
        motion.TweenCallback(Callable.From(() =>
        {
            if (_motion != motion) return;
            _motion = null;
            Cancel();
            onFinished();
        }));
        return true;
    }

    public void Cancel()
    {
        _motion?.Kill();
        _motion = null;
        _gesture?.End();
        _gesture = null;
        EndLook();
        _yard.Verb = _fence.Verb = "";
        _yard.Phase = _fence.Phase = -1;
        Redraw();
    }

    private void Redraw()
    {
        _yard.QueueRedraw();
        _fence.QueueRedraw();
    }
}
