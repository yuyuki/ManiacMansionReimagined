#nullable enable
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
        int rings = mail.Advance(delta, _yard.Visible ? YardMailbox.Garden : YardMailbox.Fence, _ed == null, _ed != null);
        if (rings > 0) { GetNode<AudioStreamPlayer>("Doorbell").Play(); RefreshYard(); }
        if (_ed == null)
        {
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
    private Polygon2D _bedroomDoor = null!;
    private Label _subtitleEd = null!;
    private int _shownRoom;
    private string? _pose;

    private void ShowInterior()
    {
        var mail = _entrance.Mail;
        if (mail.Interior != _shownRoom)
        {
            bool visible = mail.Interior != 0;
            if (visible && _traveller == null)
            {
                _bedroomDoor = _interior.GetNode<Polygon2D>("Passage/Door");
                _traveller = CreateEd();
                _interior.AddChild(_traveller);
                _traveller.InitializeStationary(Orientation.Front);
                _subtitleEd = Caption(_interior, 30, 42);
                _subtitleEd.Name = "Line";
                _subtitleEd.ZIndex = 16;
            }
            if (visible)
            {
                _interior.Texture = GD.Load<Texture2D>($"res://assets/rooms/room_{mail.Interior}.png");
                // The door is painted into the background. Pivot that same region over the dark opening.
                _bedroomDoor.GetParent<Polygon2D>().Visible = mail.Interior == YardMailbox.Bedroom;
                if (mail.Interior == YardMailbox.Bedroom) _bedroomDoor.Texture = _interior.Texture;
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
            _yard.ProcessMode = _fence.ProcessMode = _modal.ProcessMode = mode;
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
        float progress = (float)(trip.Travel % 5 / 5);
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

        void Descend(Vector2 from, Vector2 to, int steps, float t)
        {
            // Each tread takes half a cycle. Seek from journey time even on late camera cuts.
            float step = t * steps;
            float planted = Mathf.Floor(step);
            float transfer = Mathf.SmoothStep(.12f, .94f, step - planted);
            actor.Position = new(Mathf.Lerp(from.X, to.X, t),
                Mathf.Lerp(from.Y, to.Y, (planted + transfer) / steps));
            Pose("walk", Orientation.Front, 0);
            player.Seek((step * .5f % 1) * player.CurrentAnimationLength, true);
        }

        switch (_shownRoom)
        {
            case YardMailbox.Bedroom:
                float walk = (float)trip.Walk;
                const float contact = 3.28f;
                // Project the free edge into the hall. The right jamb stays fixed.
                float swing = Mathf.SmoothStep(contact, 4, walk) * (1 - Mathf.SmoothStep(4.98f, 5.5f, walk));
                float angle = swing * Mathf.DegToRad(83);
                float depth = Mathf.Sin(angle);
                float left = 1404 - 244 * Mathf.Cos(angle);
                _bedroomDoor.Polygon = [new(left, 208 + 52 * depth), new(1404, 208),
                    new(1404, 639), new(left, 639 - 40 * depth)];
                _bedroomDoor.SelfModulate = Colors.White.Lerp(new Color(.56f, .58f, .7f), depth);
                _bedroomDoor.ZIndex = walk >= 4.98f ? 8 : 0;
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
                    player.Pause();
                    player.Seek(0, true);
                    var arm = actor.Rig.GetNode<Bone2D>("Skeleton/Hip/Chest/ArmR");
                    var forearm = arm.GetNode<Bone2D>("ForearmR");
                    float reach = Mathf.SmoothStep(3, contact, walk) * (1 - Mathf.SmoothStep(3.43f, 4, walk));
                    float push = Mathf.SmoothStep(contact, 3.43f, walk);
                    arm.Rotation = Mathf.Lerp(arm.Rotation, -.96f - .23f * push, reach);
                    forearm.Rotation = Mathf.Lerp(forearm.Rotation, -1.87f + .56f * push, reach);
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
                Walk(new(1130, 580), new(95, 630), Orientation.Left, progress, 5);
                break;
            case 12:
                if (progress < .36f)
                    Descend(new(162, 365), new(110, 600), 9, progress / .36f);
                else
                    Walk(new(110, 600), new(1310, 655), Orientation.Right, (progress - .36f) / .64f, 3.2f);
                break;
            case 13:
                if (progress < .3f)
                    Descend(new(1740, 360), new(1820, 600), 8, progress / .3f);
                else
                    Walk(new(1820, 600), new(420, 650), Orientation.Left, (progress - .3f) / .7f, 3.5f);
                break;
            case 11:
                actor.Scale = Vector2.One * Mathf.Lerp(.68f, .9f, progress);
                Walk(new(925, 545), new(950, 850), Orientation.Front, progress, 5);
                break;
            case 10:
                if (progress < .4f)
                    Descend(new(1120, 365), new(1000, 660), 8, progress / .4f);
                else
                    Walk(new(1000, 660), new(135, 710), Orientation.Left, (progress - .4f) / .6f, 3);
                break;
        }
    }

    private static readonly Vector2 Inside = new(787, 599);

    private static CharacterView CreateEd()
    {
        var rig = GD.Load<PackedScene>("res://assets/sprites/weird_ed/weird_ed.tscn").Instantiate<Node2D>();
        var actor = new CharacterView { Name = EdProfile.Id, Rig = rig, Stride = rig.GetMeta("walk_stride").AsSingle() };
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
