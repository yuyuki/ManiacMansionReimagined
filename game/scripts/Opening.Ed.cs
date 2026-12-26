#nullable enable
using System.Collections.Generic;
using System.Linq;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;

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
            if (!mail.EdEnRoute || (_visitTime += delta) < 3) return;
            SpawnEd(Inside);
            BeginDoor(VisitPhase.OpeningOut);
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

    private static readonly Vector2 Inside = new(787, 599);

    private void SpawnEd(Vector2 feet)
    {
        var rig = GD.Load<PackedScene>("res://assets/sprites/weird_ed/weird_ed.tscn").Instantiate<Node2D>();
        _ed = new CharacterView { Name = EdProfile.Id, Rig = rig, Stride = rig.GetMeta("walk_stride").AsSingle() };
        _ed.AddChild(rig);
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
