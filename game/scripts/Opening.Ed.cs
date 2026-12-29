#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private enum VisitPhase { Home, OpeningOut, WalkingOut, ClosingOut, Waiting, OpeningIn, WalkingIn, ClosingIn, Dismissing, Turning, Collecting, Reaching, Returning }
    private static readonly Vector2 EdDoor = new(810, 625);
    private CharacterView? _ed;
    private VisitPhase _visitPhase;
    private double _visitTime;
    private long _revision, _visit;
    private bool _approachingEd, _signWarning;
    private Queue<Vector2> _edRoute = new();

    private EdProfile? _edProfile;
    private EdProfile Ed => _edProfile ??= new EdProfile(
        Godot.FileAccess.GetFileAsString("res://data/dialogue/weird_ed.json"), _english ? "en" : "fr");

    private DialogueContext? EdContext()
    {
        if (_stage != OpeningStage.Room || !_yard.Visible || _exiting || _ed == null ||
            _visitPhase != VisitPhase.Waiting || _party[_active].IsMoving ||
            _party[_active].Position.DistanceTo(_ed.Position) > 100 * _yard.Projection().Scale) return null;
        var mail = _entrance.Mail;
        List<string> facts = [
            _entrance.DoorOpen ? "door_open" : "door_closed",
            mail.Open ? "mailbox_open" : "mailbox_closed",
            mail.FlagRaised ? "flag_up" : "flag_down",
            _entrance.VentOpen ? "vent_open" : "vent_closed"
        ];
        if (mail.ParcelVisible) facts.Add("parcel_visible");
        return new(_english ? "en" : "fr", EdProfile.Id, _team[_active], "yard", "doorbell",
            [], facts, 0, _revision, _signWarning);
    }

    private void OnEdTurn(bool dismiss)
    {
        _signWarning = false;
        if (!dismiss || _ed == null || _visitPhase != VisitPhase.Waiting) return;
        _revision++;
        _visitPhase = VisitPhase.Dismissing;
        Say(_ed, Ed.Line(Ed.Farewell));
    }

    private void AdvanceEd(double delta)
    {
        var mail = _entrance.Mail;
        int room = _hall.Visible || _kitchen.Visible ? YardMailbox.Hall : _yard.Visible ? YardMailbox.Garden : YardMailbox.Fence;
        int rings = mail.Advance(delta, room, _ed == null, _ed != null);
        if (rings > 0) { GetNode<AudioStreamPlayer>("Doorbell").Play(); RefreshYard(); }
        if (_ed == null)
        {
            if (mail.Journey is { Room: YardMailbox.Hall } trip && !mail.EdFriendly && InterceptHall(trip))
                return;
            ShowInterior();
            if (!mail.AtDoor) return;
            SpawnEd(Inside);
            BeginDoor(VisitPhase.OpeningOut);
            SwingDoor(mail.Journey!.Opening);
            return;
        }
        if (_visitPhase is VisitPhase.OpeningOut or VisitPhase.OpeningIn or VisitPhase.ClosingOut or VisitPhase.ClosingIn)
        {
            SwingDoor(delta);
            return;
        }
        if (_visitPhase is VisitPhase.WalkingOut or VisitPhase.WalkingIn) LightAtThreshold();
        if (_visitPhase == VisitPhase.Dismissing)
        {
            if (_speaker == _ed) return;
            _visitPhase = VisitPhase.Turning;
            _visitTime = 0.65;
            Face(_ed, Animations.Orientation.Back);
            return;
        }
        // After dismissing the visitor, Ed still takes care of any parcel before going inside.
        if (_visitPhase is VisitPhase.Waiting or VisitPhase.Turning)
        {
            if (_approachingEd || _dialoguePanel != null || _modal.Visible || (_visitTime -= delta) > 0) return;
            _revision++;
            if (!mail.ParcelVisible) { BeginDoor(VisitPhase.OpeningIn); return; }
            _visitPhase = VisitPhase.Collecting;
            _edRoute = YardPath.Route(EdDoor, new(167, 708));
        }
        if (_ed.IsMoving || _visitPhase == VisitPhase.Reaching) return;
        if (_edRoute.TryDequeue(out var target))
        {
            if (!_ed.TryMoveInRoom(target)) EndVisit();
            return;
        }
        if (_visitPhase == VisitPhase.WalkingOut) { BeginDoor(VisitPhase.ClosingOut); return; }
        if (_visitPhase == VisitPhase.WalkingIn) { BeginDoor(VisitPhase.ClosingIn); return; }
        if (_visitPhase == VisitPhase.Returning) { BeginDoor(VisitPhase.OpeningIn); return; }
        void Return()
        {
            _visitPhase = VisitPhase.Returning;
            _edRoute = YardPath.Route(new(167, 708), EdDoor);
        }
        if (!mail.ParcelVisible || YardGesture.Begin(_ed, new Vector2(-55, -8) * _yard.Projection().Scale) is not { } gesture)
        {
            Return();
            return;
        }
        _visitPhase = VisitPhase.Reaching;
        long visit = _visit;
        var motion = _ed.CreateTween();
        var pose = Callable.From<float>(weight => gesture.Pose(weight, Vector2.Zero));
        motion.TweenMethod(pose, 0f, 1f, .42);
        motion.TweenCallback(Callable.From(() =>
        {
            if (visit != _visit || _visitPhase != VisitPhase.Reaching || !mail.ParcelVisible || !mail.EdEnRoute) return;
            mail.Arrive();
            RefreshYard();
        }));
        motion.TweenMethod(pose, 1f, 0f, .36);
        motion.TweenCallback(Callable.From(() => { gesture.End(); Return(); }));
    }

    private TextureRect _interior = null!;
    private CharacterView? _traveller;
    private Polygon2D _interiorDoor = null!;
    private Label _subtitleEd = null!;
    private int _shownRoom;
    private string? _pose;

    private Polygon2D _vaultWheel = null!;
    private Node2D _foreground = null!;
    private const float RoomStretch = 1900f / 1536;

    // Sample the painted scenery in source pixels; characters use viewport coordinates.
    private void PreparePassage(int room)
    {
        var passage = _interiorDoor.GetParent<Polygon2D>();
        passage.Visible = room is YardMailbox.Bedroom or 13 or 11;
        _vaultWheel.Visible = room == 13;
        _vaultWheel.Rotation = 0;
        foreach (var piece in _foreground.GetChildren()) piece.QueueFree();

        void Cover(float x, float y, float width, float height)
        {
            Vector2[] corners = [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];
            _foreground.AddChild(new Polygon2D { Polygon = corners, UV = corners, Texture = _interior.Texture });
        }
        if (room == 38) Cover(0, 204, 48, 450);
        if (room == 12)
        {
            // Feet disappear below the landing, behind the balustrade.
            Cover(1044, 600, 490, 180);
            Cover(1077, 477, 415, 19);
            Cover(1077, 587, 415, 16);
            Cover(1079, 496, 26, 95);
            Cover(1461, 496, 27, 95);
            for (int i = 0; i < 11; i++) Cover(1117 + i * 31.5f, 496, 14, 92);
        }
        if (!passage.Visible) return;
        (float x, float top, float right, float bottom) = room switch
        {
            13 => (288, 220, 445, 524),
            11 => (641, 140, 886, 523),
            _ => (938, 208, 1135, 639)
        };
        _interiorDoor.Texture = _interior.Texture;
        _interiorDoor.UV = [new(x, top), new(right, top), new(right, bottom), new(x, bottom)];
        ((ShaderMaterial)_interiorDoor.Material).SetShaderParameter("bounds", new Vector2(top, bottom));
        float a = Mathf.Round(x * RoomStretch), b = Mathf.Round(right * RoomStretch);
        passage.Polygon = [new(a, top), new(b, top), new(b, bottom), new(a, bottom)];
        if (room != 13) return;

        // Only rotate the inner disc; the rim and the steel panel remain stationary.
        var disc = new Vector2[48];
        var uv = new Vector2[disc.Length];
        Vector2 centre = new(366, 382);
        for (int i = 0; i < disc.Length; i++)
        {
            disc[i] = Vector2.Right.Rotated(Mathf.Tau * i / disc.Length) * 29;
            uv[i] = centre + disc[i];
        }
        _vaultWheel.Texture = _interior.Texture;
        _vaultWheel.Position = new(centre.X * RoomStretch, centre.Y);
        _vaultWheel.Polygon = disc;
        _vaultWheel.UV = uv;
    }

    private void PivotPanel(float swing, bool hingeLeft, bool inFront = false)
    {
        var rect = _interiorDoor.GetParent<Polygon2D>().Polygon;
        float angle = swing * Mathf.DegToRad(83);
        float depth = Mathf.Sin(angle);
        float width = (rect[1].X - rect[0].X) * Mathf.Cos(angle);
        float edge = hingeLeft ? rect[0].X + width : rect[1].X - width;
        Vector2 top = new(edge, rect[0].Y + 52 * depth);
        Vector2 bottom = new(edge, rect[2].Y - 40 * depth);
        _interiorDoor.Polygon = hingeLeft ? [rect[0], top, bottom, rect[3]] : [top, rect[1], rect[2], bottom];
        _interiorDoor.SelfModulate = Colors.White.Lerp(new Color(.56f, .58f, .7f), depth);
        _interiorDoor.ZIndex = inFront ? 40 : 0;
    }

    private const float HallDescentSeconds = 4.6f;
    private static ReadOnlySpan<int> HallSteps =>
        [180, 203, 228, 255, 282, 313, 328, 353, 384, 414, 446, 479, 515, 550, 586, 624, 661];

    private static void SampleStairs(CharacterView actor, AnimationPlayer player,
        float fromX, float toX, ReadOnlySpan<int> treads, float t, float curve)
    {
        // Half a walk cycle per tread, including cuts mid-flight.
        float step = t * (treads.Length - 1);
        int planted = Mathf.Min(Mathf.FloorToInt(step), treads.Length - 2);
        float transfer = Mathf.SmoothStep(.12f, .94f, step - planted);
        float height = Mathf.Lerp(treads[planted], treads[planted + 1], transfer);
        actor.Position = new(Mathf.Lerp(fromX, toX, t) + curve * Mathf.Sin(Mathf.Pi * t), height);
        player.Seek((step * .5f % 1) * player.CurrentAnimationLength, true);
    }

    private void ShowInterior()
    {
        var mail = _entrance.Mail;
        if (mail.Interior != _shownRoom)
        {
            bool visible = mail.Interior != 0;
            if (visible && _traveller == null)
            {
                _interiorDoor = _interior.GetNode<Polygon2D>("Passage/Door");
                _vaultWheel = new Polygon2D { Name = "Wheel" };
                _interior.AddChild(_vaultWheel);
                _foreground = new Node2D { Scale = new(RoomStretch, 1), ZIndex = 40 };
                _interior.AddChild(_foreground);
                _traveller = CreateEd();
                _interior.AddChild(_traveller);
                _traveller.InitializeStationary(Orientation.Front);
                _subtitleEd = Caption(_interior, 30, 42);
                _subtitleEd.Name = "Line";
                _subtitleEd.ZIndex = 50;
            }
            if (visible)
            {
                _interior.Texture = GD.Load<Texture2D>($"res://assets/rooms/room_{mail.Interior}.png");
                PreparePassage(mail.Interior);
                _hover.Hide();
                if (_touchIndex >= 0)
                {
                    _touchIndex = -1;
                    _touchRoom = null;
                    _touchConsumed = _ignoreRelease = true;
                }
                _interior.MoveToFront();
            }
            var mode = visible ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
            _hall.ProcessMode = _yard.ProcessMode = _fence.ProcessMode = _modal.ProcessMode = mode;
            if (_dialoguePanel != null) _dialoguePanel.ProcessMode = mode;
            _interior.Visible = visible;
            _interior.ProcessMode = visible ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
            _shownRoom = mail.Interior;
            _pose = null;
        }
        if (_shownRoom == 0 || mail.Journey is not { } trip) return;

        var actor = _traveller!;
        _subtitleEd.Text = trip.Line is { } line
            ? string.Format(TextFor("line"), TextFor(EdProfile.Id), Ed.Line(line)) : "";
        actor.Scale = Vector2.One * .76f;
        actor.Modulate = Colors.White;
        float time = (float)trip.RoomTime;
        var player = actor.Rig!.GetNode<AnimationPlayer>("AnimationPlayer");
        void Pose(string clip, Orientation direction, float rate = 1)
        {
            if (_pose != clip || actor.Facing != direction)
            {
                actor.CancelPlayback();
                actor.PlayClip(clip, direction, AnimationPriority.Cinematic, ClipFallback.SafeIdle);
                _pose = clip;
            }
            player.SpeedScale = rate;
        }
        void Walk(Vector2 from, Vector2 to, Orientation direction, float t, float seconds)
        {
            actor.Position = from.Lerp(to, t);
            float stride = direction is Orientation.Front or Orientation.Back
                ? actor.Rig!.GetMeta("depth_stride").AsSingle() : actor.Stride;
            Pose("walk", direction, from.DistanceTo(to) * .95f / (stride * actor.Scale.X * seconds));
        }

        void Descend(float fromX, float toX, ReadOnlySpan<int> treads, float t, float curve = 0)
        {
            Pose("walk", Orientation.Front, 0);
            SampleStairs(actor, player, fromX, toX, treads, t, curve);
        }

        void Reach(float weight, float upper, float lower)
        {
            player.Pause();
            player.Seek(0, true);
            var arm = actor.Rig.GetNode<Bone2D>("Skeleton/Hip/Chest/ArmR");
            var forearm = arm.GetNode<Bone2D>("ForearmR");
            arm.Rotation = Mathf.Lerp(arm.Rotation, upper, weight);
            forearm.Rotation = Mathf.Lerp(forearm.Rotation, lower, weight);
        }

        switch (_shownRoom)
        {
            case YardMailbox.Bedroom:
                float walk = (float)trip.Walk;
                const float contact = 3.28f;
                // Project the free edge into the hall. The right jamb stays fixed.
                float swing = Mathf.SmoothStep(contact, 4, walk) * (1 - Mathf.SmoothStep(4.98f, 5.5f, walk));
                PivotPanel(swing, false, walk >= 4.98f);
                if (walk < 0)
                {
                    actor.Position = new(420, 670);
                    Pose("speak", walk < -1.6f ? Orientation.Front : Orientation.Right);
                }
                else if (walk < 3) Walk(new(420, 670), new(1136, 665), Orientation.Right, walk / 3, 3);
                else if (walk < 4)
                {
                    actor.Position = new(1136, 665);
                    Pose("idle", Orientation.Right);
                    // Hold the profile while reaching, then follow the handle until release.
                    float reach = Mathf.SmoothStep(3, contact, walk) * (1 - Mathf.SmoothStep(3.43f, 4, walk));
                    float push = Mathf.SmoothStep(contact, 3.43f, walk);
                    Reach(reach, -.96f - .23f * push, -1.87f + .56f * push);
                }
                else
                {
                    float exit = (walk - 4) / 1.5f;
                    if (exit < .5f)
                        Walk(new(1136, 665), new(1260, 660), Orientation.Right, exit * 2, .75f);
                    else
                    {
                        float through = (exit - .5f) * 2;
                        actor.Scale *= 1 - through * .16f;
                        Walk(new(1260, 660), new(1260, 592), Orientation.Back, through, .75f);
                        actor.Modulate = Colors.White.Lerp(new Color(.26f, .24f, .42f), through);
                    }
                }
                break;
            case 38:
                // The bedroom door has closed behind Ed. Walk into the side passage.
                if (time < 4.35f)
                    Walk(new(1130, 575), new(126, 606), Orientation.Left, time / 4.35f, 4.35f);
                else
                {
                    float t = (time - 4.35f) / .65f;
                    Walk(new(126, 606), new(20, 566), Orientation.Left, t, .65f);
                    actor.Modulate = Colors.White.Lerp(HallShadow, t);
                }
                break;
            case 12:
                if (time < 4.5f)
                {
                    float t = time / 4.5f;
                    actor.Scale *= .77f + .23f * t;
                    Descend(294, 100, [142, 157, 179, 201, 224, 249, 275, 301, 327,
                        355, 383, 411, 440, 471, 502, 534, 566, 601], t);
                }
                else if (time < 8.75f)
                    Walk(new(100, 601), new(1240, 563), Orientation.Right, (time - 4.5f) / 4.25f, 4.25f);
                else
                {
                    float t = (time - 8.75f) / 1.25f;
                    Walk(new(1240, 563), new(1470, 677), Orientation.Right, t, 1.25f);
                    float step = 5 * t;
                    actor.Position = new(actor.Position.X, 563 + 23 * (Mathf.Floor(step)
                        + Mathf.SmoothStep(.12f, .94f, step % 1)));
                    player.SpeedScale = 0;
                    player.Seek((step * .5f % 1) * player.CurrentAnimationLength, true);
                    actor.Modulate = Colors.White.Lerp(new Color(.65f, .62f, .78f), t);
                }
                break;
            case 13:
                float open = Mathf.SmoothStep(10.35f, 11.12f, time);
                PivotPanel(open, true);
                _vaultWheel.Visible = time <= 10.35f;
                float turn = Mathf.SmoothStep(9.68f, 10.18f, time);
                _vaultWheel.Rotation = turn * Mathf.Tau / 3;
                if (time < 4.4f)
                {
                    float t = time / 4.4f;
                    actor.Scale *= .77f + .23f * t;
                    Descend(1640, 1814, [145, 167, 190, 213, 236, 260, 285, 310, 335,
                        361, 387, 414, 441, 468, 496, 525, 555, 587], t);
                }
                else if (time < 9.35f)
                    Walk(new(1814, 587), new(510, 605), Orientation.Left, (time - 4.4f) / 4.95f, 4.95f);
                else if (time < 11)
                {
                    actor.Position = new(510, 605);
                    Pose("idle", Orientation.Left);
                    float grip = Mathf.SmoothStep(9.35f, 9.68f, time) * (1 - Mathf.SmoothStep(10.18f, 10.68f, time));
                    Reach(grip, -.92f - .42f * turn, -1.72f + .7f * turn);
                }
                else
                {
                    float t = time - 11;
                    actor.Scale *= 1 - .16f * t;
                    Walk(new(510, 605), new(472, 500), Orientation.Back, t, 1);
                    actor.Modulate = Colors.White.Lerp(HallShadow, t);
                }
                break;
            case 11:
                // Objects 160 and 149 represent the same open passage.
                PivotPanel(1, false);
                actor.Modulate = HallShadow.Lerp(Colors.White, Mathf.SmoothStep(0, .85f, time));
                actor.Scale = Vector2.One * Mathf.Lerp(.64f, .96f, Mathf.Min(1, time / 3.6f));
                if (time < 3.6f)
                    Walk(new(930, 502), new(950, 839), Orientation.Front, time / 3.6f, 3.6f);
                else
                    Descend(950, 950, [839, 886, 935, 985, 1035, 1085], (time - 3.6f) / 1.4f);
                break;
            case 10:
                if (time < HallDescentSeconds)
                {
                    float t = time / HallDescentSeconds;
                    actor.Scale *= .7f + .3f * t;
                    Descend(1040, 1000, HallSteps, t, 110);
                }
                else if (time < 8.45f)
                    Walk(new(1000, 661), new(193, 745), Orientation.Left, (time - HallDescentSeconds) / 3.85f, 3.85f);
                else
                {
                    actor.Position = new(193, 745);
                    Pose("idle", Orientation.Left);
                    Reach(Mathf.SmoothStep(8.45f, 8.88f, time), -.98f, -1.87f);
                }
                break;
        }
    }

    private static readonly Vector2 Inside = new(787, 599);

    private static CharacterView CreateEd() => CreateVisitor(EdProfile.Id);

    private static CharacterView CreateVisitor(string id)
    {
        var rig = GD.Load<PackedScene>($"res://assets/sprites/{id}/{id}.tscn").Instantiate<Node2D>();
        var actor = new CharacterView { Name = id, Rig = rig, Stride = rig.GetMeta("walk_stride").AsSingle() };
        actor.AddChild(rig);
        return actor;
    }

    private void SpawnEd(Vector2 feet)
    {
        _ed = CreateEd();
        _yard.GetNode<Node2D>("Party").AddChild(_ed);
        var map = _yard.Projection();
        Place(_ed, _yard, new(map.ProjectX(feet.X), map.ProjectY(feet.Y)), Animations.Orientation.Front);
        _visit++;
        _revision++;
    }

    private void WaitOutside()
    {
        var mail = _entrance.Mail;
        var map = _yard.Projection();
        _visitPhase = VisitPhase.Waiting;
        _visitTime = 12;
        _signWarning = false;
        if (_yard.Visible && _speaker == null && !_playing && _dialoguePanel == null)
        {
            bool near = _party.Any(a => _yard.IsAncestorOf(a) && a.Position.DistanceTo(_ed!.Position) <= 250 * map.Scale);
            _signWarning = near && !mail.ParcelVisible;
            Say(_ed!, Ed.Line(mail.ParcelVisible ? "parcel" : near ? "warning" : "trick"));
        }
    }

    private void BeginDoor(VisitPhase phase)
    {
        _visitTime = 0;
        _visitPhase = phase;
        if (phase is VisitPhase.OpeningIn or VisitPhase.OpeningOut) _entrance.BeginEdPassage();
        if (phase is VisitPhase.OpeningOut or VisitPhase.ClosingIn) _ed!.Hide();
        if (phase == VisitPhase.OpeningIn) Face(_ed!, Animations.Orientation.Back);
        if (phase == VisitPhase.ClosingOut) Face(_ed!, Animations.Orientation.Front);
    }

    private void SwingDoor(double delta)
    {
        bool opening = _visitPhase is VisitPhase.OpeningOut or VisitPhase.OpeningIn;
        float t = Mathf.SmoothStep(0, 1, (float)((_visitTime += delta) / (opening ? .48 : .38)));
        _visuals.SetVisitDoor(opening ? t : 1 - t);
        if (t < 1) return;
        if (_visitPhase == VisitPhase.ClosingIn) { EndVisit(); return; }
        if (_visitPhase == VisitPhase.ClosingOut) { _entrance.EndEdPassage(); WaitOutside(); return; }

        bool leaving = _visitPhase == VisitPhase.OpeningOut;
        _visitPhase = leaving ? VisitPhase.WalkingOut : VisitPhase.WalkingIn;
        _edRoute.Enqueue(leaving ? EdDoor : Inside);
        _ed!.Show();
        LightAtThreshold();
    }

    private static readonly Color HallShadow = new("241932");

    private void LightAtThreshold()
    {
        var map = _yard.Projection();
        float light = Mathf.SmoothStep(map.ProjectY(Inside.Y), map.ProjectY(EdDoor.Y), _ed!.Position.Y);
        _ed.Scale = Vector2.One * (_yard.ActorScale * map.Scale * Mathf.Lerp(.85f, 1, light));
        _ed.Modulate = HallShadow.Lerp(Colors.White, light) with { A = Mathf.Min(1, light * 5) };
    }

    private void EndVisit()
    {
        if (_speaker == _ed) Silence();
        _edRoute.Clear();
        _entrance.EndEdPassage();
        _visuals.SetVisitDoor(0);
        _ed!.QueueFree();
        _ed = null;
        _visitPhase = VisitPhase.Home;
        _visitTime = 0;
        _entrance.Mail.EndVisit();
        _revision++;
    }
}
