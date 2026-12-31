#nullable enable
using Godot;
using ManiacMansionReimagined.Characters;

namespace ManiacMansionReimagined.Animations;

/// <summary>Procedural profile action. All distances below are in the individual skeleton's rest space.</summary>
internal sealed class YardGesture
{
    private readonly CharacterView _actor;
    private readonly AnimationPlayer _player;
    private readonly Bone2D _hip, _chest, _head, _arm, _forearm, _farArm;
    private readonly Leg _left, _right;
    private readonly Vector2 _target, _restHip;
    private readonly float _restChest, _restHead, _restArm, _restForearm, _restFarArm;
    private readonly float _unit;

    public static YardGesture? Begin(CharacterView actor, Vector2 offset)
    {
        var rig = actor.Rig;
        if (actor.IsMoving || rig?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer") is not { } player ||
            rig.GetNodeOrNull<Skeleton2D>("Skeleton") is not { } skeleton ||
            skeleton.GetNodeOrNull<Bone2D>("Hip") is not { } hip ||
            !offset.IsFinite() || Mathf.IsZeroApprox(offset.X)) return null;
        foreach (var path in new[] { "Chest", "Chest/Head", "Chest/ArmR", "Chest/ArmR/ForearmR",
            "Chest/ArmL", "ThighR", "ThighR/ShinR", "ThighR/ShinR/FootR",
            "ThighL", "ThighL/ShinL", "ThighL/ShinL/FootL" })
            if (hip.GetNodeOrNull<Bone2D>(path) == null) return null;

        var facing = offset.X < 0 ? Orientation.Left : Orientation.Right;
        if (actor.PlayClip("idle", facing, AnimationPriority.Idle, ClipFallback.Refuse) != ClipRequestResult.Played ||
            actor.PlayClip("idle", facing, AnimationPriority.Action, ClipFallback.Refuse) != ClipRequestResult.Played)
            return null;
        // Freeze a clean profile pose, never a partially blended step.
        player.Stop();
        player.Play("idle", 0);
        player.Advance(0);
        player.Pause();
        var gesture = new YardGesture(actor, player, hip, skeleton.ToLocal(actor.GetParent<Node2D>()
            .ToGlobal(actor.Position + offset)));
        if (gesture.Pose(1, Vector2.Zero))
        {
            gesture.Pose(0, Vector2.Zero);
            return gesture;
        }
        gesture.End();
        return null;
    }

    private YardGesture(CharacterView actor, AnimationPlayer player, Bone2D hip, Vector2 target)
    {
        _actor = actor;
        _player = player;
        _hip = hip;
        _target = target;
        _unit = Mathf.Abs(target.X) / 400f;
        _chest = hip.GetNode<Bone2D>("Chest");
        _head = _chest.GetNode<Bone2D>("Head");
        _arm = _chest.GetNode<Bone2D>("ArmR");
        _forearm = _arm.GetNode<Bone2D>("ForearmR");
        _farArm = _chest.GetNode<Bone2D>("ArmL");
        _left = new(hip, "L");
        _right = new(hip, "R");
        _restHip = hip.Position;
        _restChest = _chest.Rotation;
        _restHead = _head.Rotation;
        _restArm = _arm.Rotation;
        _restForearm = _forearm.Rotation;
        _restFarArm = _farArm.Rotation;
    }

    internal Vector2 GripGlobal => _forearm.ToGlobal(Vector2.Down * _forearm.GetLength());

    public void FollowPoint(float weight, Vector2 globalPoint)
    {
        PoseAt(weight, _hip.GetParent<Skeleton2D>().ToLocal(globalPoint));
    }

    public bool Pose(float weight, Vector2 follow) => PoseAt(weight, _target + follow * _unit);

    private bool PoseAt(float weight, Vector2 target)
    {
        float reach = _forearm.Position.Length() + _forearm.GetLength();
        float crouch = Mathf.Clamp((target.Y + 650) / 590, 0, 1);
        float lean = Mathf.Lerp(.36f, 1.39f, crouch);
        var shoulder = _restHip + _chest.Position + _arm.Position.Rotated(lean);
        var delta = target - shoulder;
        const float maxDrop = 370;
        float reachSquared = Mathf.Pow(.98f * reach, 2);
        // At full crouch, move the shoulder closer if the usual elbow bend puts the grip out of reach.
        float vertical = Mathf.Max(0, delta.Y - maxDrop);
        float horizontal = Mathf.Sqrt(Mathf.Max(0, reachSquared - vertical * vertical));
        float shift = Mathf.Clamp(delta.X - Mathf.Min(.65f * reach, horizontal), -45, 95);
        float drop = Mathf.Max(crouch * 205, delta.Y -
            Mathf.Sqrt(Mathf.Max(0, reachSquared - Mathf.Pow(delta.X - shift, 2))));
        var pelvis = _restHip + weight * new Vector2(shift, Mathf.Min(drop, maxDrop));
        // A sideways reach can otherwise straighten one leg past its full length.
        pelvis.Y = Mathf.Max(pelvis.Y, Mathf.Max(_left.MinHipY(pelvis.X), _right.MinHipY(pelvis.X)));
        _hip.Position = pelvis;
        _left.Plant(_hip.Position);
        _right.Plant(_hip.Position);
        _chest.Rotation = Mathf.Lerp(_restChest, lean, weight);
        _head.Rotation = _restHead - weight * lean * .52f;
        _farArm.Rotation = _restFarArm - weight * (lean + .35f);

        delta = target - (_hip.Position + _chest.Position + _arm.Position.Rotated(_chest.Rotation));
        var (upper, bend) = Solve(delta, _forearm.Position.Length(), _forearm.GetLength(), -1);
        _arm.Rotation = Mathf.LerpAngle(_restArm, upper - _chest.Rotation, weight);
        _forearm.Rotation = Mathf.LerpAngle(_restForearm, bend, weight);
        return delta.Length() <= reach + 1 &&
            delta.Length() >= Mathf.Abs(_forearm.Position.Length() - _forearm.GetLength()) - 1;
    }

    private static (float Upper, float Bend) Solve(Vector2 delta, float a, float b, int direction)
    {
        float cosine = (delta.LengthSquared() - a * a - b * b) / (2 * a * b);
        float bend = direction * Mathf.Acos(Mathf.Clamp(cosine, -1, 1));
        return (Vector2.Down.AngleTo(delta) - Mathf.Atan2(b * Mathf.Sin(bend), a + b * Mathf.Cos(bend)), bend);
    }

    private sealed class Leg
    {
        private readonly Bone2D _thigh, _shin, _foot;
        private readonly Bone2D? _knee;
        private readonly Vector2 _ankle;
        private readonly float _sole;

        internal Leg(Bone2D hip, string side)
        {
            _thigh = hip.GetNode<Bone2D>("Thigh" + side);
            _shin = _thigh.GetNode<Bone2D>("Shin" + side);
            _foot = _shin.GetNode<Bone2D>("Foot" + side);
            // Only profiles with a separate knee overlay need its rotation.
            _knee = _thigh.GetNodeOrNull<Bone2D>("Knee" + side);
            _ankle = hip.Position + _thigh.Transform * (_shin.Transform * _foot.Position);
            _sole = _thigh.Rotation + _shin.Rotation + _foot.Rotation;
        }

        internal float MinHipY(float x)
        {
            float span = _shin.Position.Length() + _foot.Position.Length();
            float dx = _ankle.X - x - _thigh.Position.X;
            return _ankle.Y - _thigh.Position.Y - Mathf.Sqrt(Mathf.Max(0, span * span - dx * dx));
        }

        internal void Plant(Vector2 hip)
        {
            var (upper, bend) = Solve(_ankle - hip - _thigh.Position,
                _shin.Position.Length(), _foot.Position.Length(), 1);
            _thigh.Rotation = upper;
            _shin.Rotation = bend;
            if (_knee != null) _knee.Rotation = bend / 2;
            _foot.Rotation = _sole - upper - bend;
        }
    }

    public void End()
    {
        if (!GodotObject.IsInstanceValid(_actor) || !_actor.IsInsideTree()) return;
        _actor.CancelPlayback();
        _player.Play("idle", 0);
        _player.Seek(0, true);
    }
}
