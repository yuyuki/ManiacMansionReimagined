#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using ManiacMansionReimagined.Dialogue;
using ManiacMansionReimagined.Infrastructure.Dialogue;
using ManiacMansionReimagined.Core.Dialogue;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening : Control
{
		public enum EntryPoint { Selection, Fence, Yard, Hall, Kitchen, Dungeon, Lounge, Basement, Library }
	[Export] public EntryPoint StartAt { get; set; }

	private enum OpeningStage { Selection, Card, Video, Credits, Remake, IntroTitle, Briefing, Room }
	private static readonly string[] Credits = ["production", "design", "programming", "art", "sound", "music"];
	private Tween? _scroll;

	private static readonly string[] Cast = ["dave", "razor", "bernard", "wendy", "jeff", "michael", "syd"];
	private const int PartySize = 3;
	private const int SkipY = 42;
	private const int SkipHeight = 68;
	private readonly List<string> _team = new() { Cast[0] };
	private readonly Dictionary<string, Button> _cards = new();
	private readonly Dictionary<string, Button> _biographyButtons = new();
	private readonly Dictionary<string, CharacterView> _actors = new();

	private readonly List<CharacterView> _party = new(PartySize);
	private Translation _strings = null!;
	private Button _start = null!;
	private Button _language = null!;
	private Label _title = null!;
	private Label _hint = null!;
	private Label _biography = null!;
	private string _biographyId = Cast[0];
	private AudioStreamPlayer _selectionSound = null!;
	private Control _selection = null!;
	private Control _intro = null!;
	private VideoStreamPlayer _video = null!;
	private AudioStreamPlayer _themeMusic = null!;
	private Timer _introTimer = null!;
	private Label _introCard = null!;
	private Control _credits = null!;
	private Control _remake = null!;
	private Label _introTitle = null!;
	private Label _subtitle = null!;
	private Button _skip = null!;
	private OpeningStage _stage = OpeningStage.Selection;
	private bool _english;
	private int _active;
	private bool _exiting;
	private int _touchIndex = -1;
	private Vector2 _touchOrigin;
	private double _touchTime;
	private bool _touchConsumed, _ignoreRelease;
	private RoomView? _touchRoom;

	public override void _Ready()
	{
		SetProcess(false);
		ProcessPriority = 1; // Sort after CharacterView has moved the feet.
		_english = OS.GetCmdlineUserArgs().Contains("--en");
		_selection = GetNode<Control>("Selection");
		_intro = GetNode<Control>("Intro");
		_video = GetNode<VideoStreamPlayer>("Intro/Video");
		_themeMusic = GetNode<AudioStreamPlayer>("Intro/ThemeMusic");
		_introTimer = GetNode<Timer>("Intro/StageTimer");
		_introCard = Caption(_intro, 455, 62);
		_introCard.Name = "Card";
		_credits = GetNode<Control>("Intro/Credits");
		var original = Caption(_credits, 0, 60);
		original.Name = "Heading";
		original.Modulate = new Color("ffcd59");
		for (int i = 0; i < Credits.Length; i++)
			Caption(_credits, (i + 1) * 130, 44).Name = Credits[i];
		_remake = GetNode<Control>("Intro/Remake");
		var remakeHeading = Caption(_remake, 398, 60);
		remakeHeading.Name = "Heading";
		remakeHeading.Modulate = new Color("63efde");
		Caption(_remake, 528, 44).Name = "Developer";
		_introTitle = Caption(_intro, 405, 126);
		_introTitle.Name = "Title";
		_introTitle.Modulate = new Color("ffcd59");
		_subtitle = GetNode<Label>("Intro/Subtitle");
		_strings = LoadLanguage();
		GetViewport().SizeChanged += Fit;
		Fit();
		_skip = MakeButton(_intro, "Skip", 1610, SkipY, 225, SkipHeight, FinishIntroduction);
		_introTimer.Timeout += AdvanceIntroduction;
		_video.Finished += VideoFinished;
		ShowSelection();
		_interior = GetNode<TextureRect>("EdInterior");
		SetupMenu();
		if (StartAt != EntryPoint.Selection)
		{
			_team.AddRange(Cast[1..PartySize]);
			_selection.Hide();
			_stage = OpeningStage.Briefing;
			EnterFirstRoom(StartAt is EntryPoint.Yard or EntryPoint.Fence);
			FinishBriefing();
			if (StartAt == EntryPoint.Yard) CrossGate();
			if (StartAt == EntryPoint.Dungeon)
				MoveThrough(_dungeon, JailPosition(0), Orientation.Front);
				if (StartAt == EntryPoint.Lounge)
					MoveThrough(_lounge, new(760, 790), Orientation.Front);
				if (StartAt == EntryPoint.Library)
					MoveThrough(_library, new(250, 790), Orientation.Front);
				if (StartAt == EntryPoint.Basement)
					MoveThrough(_basement, new(250, 790), Orientation.Front);
			if (StartAt == EntryPoint.Hall)
			{
				_entrance.SetFromInside(true);
				RefreshYard();
				MoveThrough(_hall, HallLanding, Orientation.Right);
			}
			if (StartAt == EntryPoint.Kitchen)
			{
				_entrance.SetFromInside(true);
				_hallState = _hallState with { Kitchen = true };
				RefreshYard();
				MoveThrough(_kitchen, KitchenLanding, Orientation.Right);
			}
		}
	}

	public override void _ExitTree()
	{
		if (_stage == OpeningStage.Room) CancelCommand();
		GetNode<AudioStreamPlayer>("Exterior").Stop();
		GetNode<AudioStreamPlayer>("Doorbell").Stop();
		GetViewport().SizeChanged -= Fit;
		_introTimer.Timeout -= AdvanceIntroduction;
		_video.Finished -= VideoFinished;
		_introTimer.Stop();
		_video.Stop();
		_themeMusic.Stop();
	}

	private void Fit()
	{
		if (_touchIndex >= 0) _touchConsumed = true;
		var area = GetViewportRect().Size;
		Scale = Vector2.One * Mathf.Min(area.X / Size.X, area.Y / Size.Y);
		Position = (area - Size * Scale) / 2;
	}

	public override void _Input(InputEvent @event)
	{
		if (_forcedCapture)
		{
			GetViewport().SetInputAsHandled();
			return;
		}
		if (_kitchenEd != null && _pursuer == null)
		{
			if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
				EndCheeseVisit();
			GetViewport().SetInputAsHandled();
			return;
		}
		if (_stage == OpeningStage.Room && _interior.Visible)
		{
			if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape })
			{
				_entrance.Mail.SkipInterior();
				ShowInterior();
			}
			GetViewport().SetInputAsHandled();
			return;
		}
		if (OS.HasFeature("android") && HandleRoomTouch(@event)) return;
		// Catch right clicks before the HUD or the margins outside the room consume them.
		if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right } click
			&& CanInteract)
		{
			GetViewport().SetInputAsHandled();
			_hover.Hide();
			if (_playing)
				ShowInventory();
			else
				ShowContext(MakeCanvasPositionLocal(click.Position));
			return;
		}
		if (HandleGameShortcut(@event)) return;
		if (@event is not InputEventKey { Pressed: true, Keycode: Key.Escape } key) return;
		if (_dialoguePanel != null)
		{
			GetViewport().SetInputAsHandled();
			if (!key.Echo) _dialoguePanel.ClosePanel();
			return;
		}

		GetViewport().SetInputAsHandled();
		if (key.Echo) return;
		if (_stage == OpeningStage.Briefing) FinishBriefing();
		else if (_stage == OpeningStage.Room && _modal.Visible) _modal.Hide();
		else if (_stage is OpeningStage.Room or OpeningStage.Selection) ShowOptions();
		else SkipIntroductionStage();
	}

	private void SkipIntroductionStage()
	{
		switch (_stage)
		{
			case OpeningStage.Card: PlayIntroductionVideo(); break;
			case OpeningStage.Video: ShowCredits(); break;
			case OpeningStage.Credits:
			case OpeningStage.Remake: ShowTitle(); break;
			case OpeningStage.IntroTitle: FinishIntroduction(); break;
		}
	}

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
		if (_stage == OpeningStage.Room && _party.Count == PartySize && key.Keycode is >= Key.Key1 and <= Key.Key3)
			Activate((int)key.Keycode - (int)Key.Key1);
		else return;
		GetViewport().SetInputAsHandled();
	}

	private void ShowSelection()
	{
		_intro.Hide();
		_selection.Show();
		_selectionSound = _selection.GetNode<AudioStreamPlayer>("SelectionSound");
		_title = Caption(_selection, 83, 55);
		_hint = Caption(_selection, 166, 29);
		_biography = Caption(_selection, 832, 28);
		_biography.Name = "Biography";
		_language = MakeButton(_selection, "Language", 1640, 55, 180, 60, () =>
		{
			_english = !_english;
			_strings = LoadLanguage();
			Refresh();
		});
		for (int i = 0; i < Cast.Length; i++)
		{
			var id = Cast[i];
			var card = MakeButton(_selection, id, 83 + i * 250, 277, 234, 482, () => Toggle(id));
			card.ToggleMode = true;
			_cards.Add(id, card);
			var rig = GD.Load<PackedScene>($"res://assets/sprites/{id}/{id}.tscn").Instantiate<Node2D>();
			var actor = new CharacterView
			{
				Name = "Actor", Rig = rig, Position = new Vector2(117, 404),
				Scale = Vector2.One * 0.74f,
				Stride = rig.GetMeta("walk_stride", id == "bernard" ? 261.12f : 0f).AsSingle()
			};
			actor.AddChild(rig);
			card.AddChild(actor);
			if (!actor.InitializeStationary(Orientation.Front))
				throw new InvalidOperationException($"Missing front pose for {id}");
			_actors.Add(id, actor);
			_biographyButtons.Add(id, MakeButton(_selection, $"Bio_{id}", 83 + i * 250, 770, 234, 48, () =>
			{
				_biographyId = id;
				RefreshBiography();
			}));
		}
		_start = MakeButton(_selection, "Start", 720, 904, 460, 86, StartGame);
		Refresh();
	}

	private Translation LoadLanguage() =>
		GD.Load<Translation>(_english ? "res://localization/en.text.translation" : "res://localization/fr.text.translation");

	private string TextFor(string key) => _strings.GetMessage($"opening.{key}");

	private void Toggle(string id)
	{
		if (!_selection.Visible || id == Cast[0] || !_cards.ContainsKey(id)) return;
		if (!_team.Remove(id))
		{
			if (_team.Count == PartySize) return;
			_team.Add(id);
		}
		_biographyId = id;
		_selectionSound.Play();
		Refresh();
	}

	private void Refresh()
	{
		_title.Text = TextFor("title");
		_hint.Text = TextFor("hint");
		_language.Text = TextFor("language");
		_start.Disabled = _team.Count != PartySize;
		_start.Text = $"{TextFor("start")}    {_team.Count - 1} / {PartySize - 1}";
		foreach (var (id, card) in _cards)
		{
			int index = _team.IndexOf(id);
			card.Disabled = id == Cast[0] || (index < 0 && _team.Count == PartySize);
			card.SetPressedNoSignal(index >= 0);
			card.Text = index < 0 ? TextFor(id) : $"{index + 1}   {TextFor(id)}";
			_biographyButtons[id].Text = TextFor("biography");
		}
		RefreshBiography();
	}

	private void RefreshBiography() => _biography.Text = TextFor($"bio.{_biographyId}");

	private void StartGame()
	{
		if (_stage != OpeningStage.Selection || _team.Count != PartySize) return;
		_selectionSound.Stop();
		_selection.Hide();
		_skip.Text = TextFor("skip");
		_introCard.Text = TextFor("intro.card");
		_introTitle.Text = TextFor("intro.title");
		_subtitle.Text = TextFor("intro.subtitle");
		_credits.GetNode<Label>("Heading").Text = TextFor("intro.original");
		_remake.GetNode<Label>("Heading").Text = TextFor("intro.remake");
		_remake.GetNode<Label>("Developer").Text = TextFor("intro.developer");
		foreach (var key in Credits)
			_credits.GetNode<Label>(key).Text = TextFor($"intro.credit.{key}");
		_intro.Show();
		SetIntroStage(OpeningStage.Card);
		_introTimer.Start(3);
	}

	private void SetIntroStage(OpeningStage stage)
	{
		_stage = stage;
		_introCard.Visible = stage == OpeningStage.Card;
		_video.Visible = stage == OpeningStage.Video;
		_credits.Visible = stage == OpeningStage.Credits;
		_remake.Visible = stage == OpeningStage.Remake;
		_introTitle.Visible = stage == OpeningStage.IntroTitle;
		_subtitle.Hide();
	}

	private void AdvanceIntroduction()
	{
		switch (_stage)
		{
			case OpeningStage.Card: PlayIntroductionVideo(); break;
			case OpeningStage.Video: ShowCredits(); break;
			case OpeningStage.Credits:
				_scroll = null;
				SetIntroStage(OpeningStage.Remake);
				_introTimer.Start(5);
				break;
			case OpeningStage.Remake: ShowTitle(); break;
		}
	}

	private void ShowTitle()
	{
		_introTimer.Stop();
		_scroll?.Kill();
		// The centered title label spans the viewport. Align to the text itself.
		var width = _introTitle.GetThemeFont("font").GetStringSize(_introTitle.Text,
			fontSize: _introTitle.GetThemeFontSize("font_size")).X;
		var left = (Size.X - width) / 2;
		_subtitle.Size = new Vector2(width, _subtitle.Size.Y);
		var below = _introTitle.Position.Y + Math.Max(_introTitle.Size.Y, _introTitle.GetCombinedMinimumSize().Y) + 10;
		_subtitle.Position = new Vector2(left + Size.X, below);
		_introTitle.Position = new Vector2(Size.X, _introTitle.Position.Y);
		SetIntroStage(OpeningStage.IntroTitle);
		_scroll = CreateTween();
		SlideIn(_scroll, _introTitle, 0);
		_scroll.TweenCallback(Callable.From(_subtitle.Show));
		SlideIn(_scroll, _subtitle, left);
		_scroll.TweenProperty(_themeMusic, "volume_linear", 0f, 2);
		_scroll.TweenCallback(Callable.From(FinishIntroduction));
	}

	private static void SlideIn(Tween tween, Label label, float x) =>
		tween.TweenProperty(label, "position:x", x, 2.5).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.Out);

	private void PlayIntroductionVideo()
	{
		SetIntroStage(OpeningStage.Video);
		const string path = "res://assets/Intro/opening.ogv";
		_video.Stream = ResourceLoader.Exists(path) ? GD.Load<VideoStream>(path) : null;
		if (_video.Stream != null) _video.Play();
		if (_video.IsPlaying()) _introTimer.Start(20); // Fallback for an interrupted video decoder.
		else ShowCredits();
	}

	private void VideoFinished() => ShowCredits();

	private void ShowCredits()
	{
		if (_stage != OpeningStage.Video) return;
		_introTimer.Stop();
		_credits.Position = new Vector2(0, Size.Y);
		SetIntroStage(OpeningStage.Credits);
		_video.Stop();
		_video.Stream = null;
		_themeMusic.Play();
		_scroll = CreateTween();
		_scroll.TweenProperty(_credits, "position:y", -_credits.Size.Y, 20);
		_scroll.TweenCallback(Callable.From(AdvanceIntroduction));
	}

	private void FinishIntroduction()
	{
		if (!_intro.Visible) return;
		SetIntroStage(OpeningStage.Briefing);
		_scroll?.Kill();
		_introTimer.Stop();
		_themeMusic.Stop();
		_video.Stop();
		_video.Stream = null;
		_intro.Hide();
		EnterFirstRoom();
	}

	private RoomView _fence = null!, _yard = null!;
	private Label _speech = null!;
	private Button _skipBriefing = null!;
	private Queue<OpeningBriefing.Cue> _cues = null!;
	private CharacterView? _walking, _speaker;
	private double _lineTime;

	private static Vector2 Mark(int slot) => new(900 + slot * 205, 915);

	private static void Place(CharacterView actor, RoomView room, Vector2 feet, Orientation facing)
	{
		var projection = room.Projection();
		if (!projection.TryMapClick(feet.X, feet.Y, out var x, out var y)
			|| !actor.Initialize(x, y, actorScale: room.ActorScale, walkRate: room.WalkRate))
			throw new InvalidOperationException($"Cannot place {actor.Name} in {room.Name}");
		actor.SetProjection(projection);
		Face(actor, facing);
	}

	private static void Face(CharacterView actor, Orientation facing)
	{
		actor.CancelPlayback();
		if (actor.PlayClip("idle", facing, AnimationPriority.Idle, ClipFallback.Refuse) != ClipRequestResult.Played)
			throw new InvalidOperationException($"Missing {facing} idle for {actor.Name}");
	}

	private void EnterFirstRoom(bool outdoors = true)
	{
		_hall = GetNode<RoomView>("Hall");
		_hallLayer = new HallLayer { Name = "HallLayer", Background = _hall.Texture };
		_hall.AddChild(_hallLayer);
		_hall.MoveChild(_hallLayer, 0);
		_dungeon = GetNode<RoomView>("Dungeon");
			_library = GetNode<RoomView>("Library");
			_lounge = GetNode<RoomView>("Lounge");
			_basement = GetNode<RoomView>("Basement");
		_kitchen = GetNode<RoomView>("Kitchen");
		_kitchenLayer = new KitchenLayer { Name = "KitchenLayer" };
		_kitchen.AddChild(_kitchenLayer);
		_kitchen.MoveChild(_kitchenLayer, 0);
		_kitchen.Hide();
		_yard = GetNode<RoomView>("Yard");
		_fence = GetNode<RoomView>("Fence");
		_yard.Hide();
		_fence.Show();
		var field = _fence.GetNode<Node2D>("Party");
		var rail = new OpeningFence { Name = "Railing", Inscription = TextFor("sign.warning").Split('|') };
		_fence.AddChild(rail);
		_fence.MoveChild(rail, 0);
		var exterior = GetNode<AudioStreamPlayer>("Exterior");
		exterior.Finished += () => exterior.Play();
		if (outdoors) exterior.Play();
		for (int i = 0; i < PartySize; i++)
		{
			var id = _team[i];
			var actor = _actors[id];
			actor.Reparent(field, false);
			actor.Name = id;
			Place(actor, _fence, Mark(i), i == 0 ? Orientation.Right : Orientation.Left);
			_party.Add(actor);
		}
		_selection.QueueFree();
		_cards.Clear();
		_biographyButtons.Clear();
		foreach (var id in Cast)
			if (!_team.Contains(id)) _actors.Remove(id);
		_speech = Caption(this, 0, 38);
		_speech.Name = "Speech";
		_speech.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
		_speech.OffsetLeft = 160;
		_speech.OffsetRight = -160;
		_speech.OffsetTop = -212;
		_speech.OffsetBottom = -42;
		_speech.VerticalAlignment = VerticalAlignment.Bottom;
		_speech.AutowrapMode = TextServer.AutowrapMode.WordSmart;
		_speech.ZIndex = 76;
		_skipBriefing = MakeButton(this, "SkipBriefing", 1610, SkipY, 225, SkipHeight, FinishBriefing);
		_skipBriefing.Text = TextFor("skip");
		_cues = new(OpeningBriefing.Sequence(new HashSet<string>(_team)));
		UpdateDepth();
		SetProcess(true);
		NextCue();
	}

	private void NextCue()
	{
		if (!_cues.TryDequeue(out var cue))
		{
			FinishBriefing();
			return;
		}
		var actor = _actors[cue.Actor];
		if (cue.Line != null)
		{
			Face(actor, cue.Actor == "dave" ? Orientation.Right : Orientation.Left);
			Say(actor, TextFor($"brief.{cue.Line}"));
			return;
		}
		var feet = Mark(_team.IndexOf(cue.Actor)) + new Vector2(cue.Offset, 0);
		if (!actor.TryMoveTo(feet)) throw new InvalidOperationException($"Missing walk for {cue.Actor}");
		_walking = actor;
	}

	private void Say(CharacterView actor, string text)
	{
		Silence();
		_speaker = actor;
		_speech.Text = string.Format(TextFor("line"), TextFor(actor.Name.ToString()), text);
		_speech.Show();
		_lineTime = Math.Max(1.6, 0.8 + text.Length / 17.0);
		if (_hallState.Holder is not int holder || actor != _party[holder]) actor.BeginDialogue(text);
	}

	private void Silence()
	{
		_visuals?.EndLook();
		if (_speaker?.CurrentLine is { } line) _speaker.EndDialogue(line);
		_speaker = null;
		_speech.Hide();
	}

	private void FinishBriefing()
	{
		if (_stage != OpeningStage.Briefing) return;
		_stage = OpeningStage.Room;
		Silence();
		_skipBriefing.Hide();
		_walking = null;
		_cues.Clear();
		for (int i = 0; i < PartySize; i++)
		{
			Place(_party[i], _fence, Mark(i), Orientation.Front);
		}
		SetupInteractions();
		Activate(0, updateAmbience: false);
	}

	public override void _Process(double delta)
	{
		if (_menu.Visible) return;
		if (_touchIndex >= 0 && !_touchConsumed)
		{
			if (!CanInteract || _touchRoom?.Visible != true) _touchConsumed = true;
			else if ((_touchTime += delta) >= 0.55)
			{
				_touchConsumed = true;
				_hover.Hide();
				if (_playing) ShowInventory();
				else ShowContext(_touchOrigin);
			}
		}
		if (_speaker != null && (_lineTime -= delta) <= 0) Silence();
		if (_stage == OpeningStage.Briefing && _speaker == null && _walking?.IsMoving != true)
		{
			if (_walking != null) Face(_walking, _walking == _party[0] ? Orientation.Right : Orientation.Left);
			_walking = null;
			NextCue();
		}
		if (_stage == OpeningStage.Room)
		{
			FollowYard();
			AdvanceRoomPuzzle(delta);
			if (_kitchenState.Advance(delta)) RefreshKitchen();
			if (_library.Visible && _libraryTorchOn != LibraryTorchOn) RefreshLounge();
			if (!_interior.Visible && (_kitchenEd == null || _pursuer != null)) AdvanceCommand();
			if (_pursuer == null && _kitchenEd == null) AdvanceEd(delta);
			AdvanceEncounters(delta);
		}
		UpdateDepth();
	}

	private bool _yardOverview;

	private void SetYardOverview(bool overview)
	{
		_yardOverview = overview;
		((ShaderMaterial)_yard.Material).SetShaderParameter("use_panorama", !overview);
		_hover.Hide();
		FollowYard();
	}

	// Keep the room in its original local coordinates for paths, props and saves.
	private void FollowYard()
	{
		if (!_yard.Visible) return;
		if (_yardOverview)
		{
			_yard.Scale = Vector2.One;
			_yard.Position = (Size - _yard.Size) / 2;
			return;
		}
		// Match the vertical bounds of panorama_uv in opening.tscn.
		const float panoramaZoom = 941f / (941f - 383f);
		_yard.Scale = Vector2.One * panoramaZoom;
		float left = Size.X * .5f - _party[_active].Position.X * panoramaZoom;
		float minLeft = Size.X - _yard.Size.X * panoramaZoom;
		_yard.Position = new Vector2(Mathf.Clamp(left, minLeft, 0), Size.Y - _yard.Size.Y * panoramaZoom);
	}

	private void UpdateDepth()
	{
		// Rig parts use relative Z indices 0..9. Give each actor a separate band.
		const int layerCount = 16;
		var visitor = _ed ?? _kitchenEd ?? _hallEd;
		int count = _party.Count + (visitor == null ? 0 : 1) + (_edna == null ? 0 : 1);
		CharacterView At(int index) => index < _party.Count ? _party[index]
			: index == _party.Count && visitor != null ? visitor : _edna!;
		for (int i = 0; i < count; i++)
		{
			var actor = At(i);
			int rank = 0;
			for (int j = 0; j < count; j++)
			{
				float y = At(j).Position.Y;
				if (y < actor.Position.Y || (y == actor.Position.Y && j < i)) rank++;
			}
			int z = rank * layerCount;
			if (actor.ZIndex != z) actor.ZIndex = z;
		}
	}

	private Control _modal = null!, _wheel = null!;
	private DialoguePanel? _dialoguePanel;
	private Panel _bag = null!;
	private InventoryGrid _inventory = null!;
	private Label _contents = null!, _hover = null!;
	private Button _detach = null!, _stamp = null!;
	private readonly YardEntrance _entrance = new();
	private YardVisuals _visuals = null!;
	private Action? _arrival;
	private Func<bool>? _doorReady;
	private float _exteriorPosition;
	private bool _playing;

	private void RefreshYard()
	{
		_revision++;
		_visuals.Refresh(YardDetails.Snapshot(_entrance));
		RefreshHall();
	}

	private void CancelCommand()
	{
		HangUp();
		_doorReady = null;
		_arrival = null;
		_approachingEd = false;
		_playing = false;
		_visuals?.Cancel();
		CancelRoomGesture();
		Silence();
		if (_hallState.Holder != _active) _party[_active].CancelPlayback();
	}

	private void AdvanceCommand()
	{
		if (_arrival == null || _party[_active].IsMoving) return;
		// A pending garden gesture can refresh an open inventory or action wheel.
		if (_modal.Visible && (!_yard.Visible || _exiting || _approachingEd)) return;
		if (_doorReady?.Invoke() == false) return;
		_doorReady = null;
		var arrived = _arrival;
		_arrival = null;
		arrived();
	}

	private void Approach(Vector2 feet, Action? arrived)
	{
		var actor = _party[_active];
		var projection = _yard.Projection();
		var start = (actor.Position - new Vector2(projection.Left, projection.Top)) / projection.Scale;
		var waypoints = YardPath.Route(start, feet);
		void Next()
		{
			if (!waypoints.TryDequeue(out var target))
			{
				arrived?.Invoke();
				return;
			}
			if (actor.TryMoveInRoom(target)) _arrival = Next;
			else
			{
				_exiting = _approachingEd = false;
				Say(actor, TextFor("yard.unavailable"));
			}
		}
		Next();
	}

	private void Choose(YardDetails target, string verb)
	{
		_modal.Hide();
		CancelCommand();
		var actor = _party[_active];
			if (_kitchen.Visible)
			{
				ChooseKitchen(target, verb);
				return;
			}
		if (_hall.Visible)
		{
			ChooseHall(target, verb);
			return;
		}
			if (_library.Visible || _lounge.Visible || _dungeon.Visible || _basement.Visible)
			{
				ChooseRoom(target, verb);
				return;
			}
		if (verb == "enter")
		{
			_exiting = true;
			Approach(target.Feet, CrossThreshold);
			return;
		}
		if (target.Id == EdProfile.Id)
		{
			long visit = _visit;
			_approachingEd = true;
			Approach(target.Feet, () =>
			{
				_approachingEd = false;
				if (_visit == visit && EdContext() != null)
				{
					if (verb == "give") GiveEdParcel();
					else OpenEdDialogue();
				}
				else Say(actor, TextFor("yard.unavailable"));
			});
			return;
		}
		if (target.Id == "sign")
		{
			FaceTarget(actor, target.Contact.X);
			Say(actor, TextFor("sign.warning").Replace('|', ' '));
			return;
		}
		if (verb == "inspect")
		{
			var key = target.Id switch
			{
				"door" when _entrance.DoorOpen => "threshold",
				"mailbox" when _entrance.Mail.Open => _entrance.MailboxContents,
				"parcel" => _entrance.Mail.Scribble ? $"scribble.{_team[_active]}" : "label",
				_ => $"{target.Id}.look"
			};
			var projection = _yard.Projection();
			var focus = target.Id == "vent" && _entrance.VentOpen
				? target.Contact + YardLayer.VentShift(1) : target.Contact;
			FaceTarget(actor, projection.Left + focus.X * projection.Scale);
			Say(actor, TextFor($"yard.{key}"));
			_visuals.Look(actor, focus);
			return;
		}
		Approach(target.Feet, () => Perform(target, verb));
	}

	private static void FaceTarget(CharacterView actor, float x)
	{
		if (Mathf.Abs(actor.Position.X - x) > 0.1f)
			Face(actor, actor.Position.X < x ? Orientation.Right : Orientation.Left);
	}

	private void Perform(YardDetails target, string verb)
	{
		var actor = _party[_active];
		if (_entrance.Refusal(target.Id, verb, _active) is { } refusal)
		{
			Say(actor, TextFor($"yard.{refusal}"));
			return;
		}
		void Contact()
		{
			if (!_playing || actor != _party[_active] ||
				!_entrance.Contact(target.Id, verb, _active, edHome: _ed == null, busy: _ed != null)) return;
			RefreshYard();
			if (_bag.IsVisibleInTree()) ShowInventory();
			else if (_wheel.IsVisibleInTree()) ShowContext(_yard.GetTransform() * _wheelPoint);
			if (verb == "ring") GetNode<AudioStreamPlayer>("Doorbell").Play();
		}
		void Finished()
		{
			_playing = false;
			string? line = verb switch
			{
				"part" => "rustle",
				"tap" => "echo",
				"open" when target.Id == "mailbox" => _entrance.MailboxContents,
				_ => null
			};
			if (line != null) Say(actor, TextFor($"yard.{line}"));
		}
		_playing = _visuals.TryPlay(actor, target.Id, verb, target.Contact, Contact, Finished);
		if (!_playing) Say(actor, TextFor("yard.unavailable"));
	}

	private void SetupInteractions()
	{
		_visuals = new YardVisuals(_yard);
		RefreshYard();
		_hover = Caption(this, 0, 29);
		_hover.Name = "Target";
		_hover.Size = new Vector2(320, 52);
		_hover.ZIndex = 77;
		_hover.Hide();
		_fence.GuiInput += input => RoomInput(_fence, input);
		_hall.GuiInput += input => RoomInput(_hall, input);
		_hall.MouseExited += _hover.Hide;
		_dungeon.GuiInput += input => RoomInput(_dungeon, input);
			_library.GuiInput += input => RoomInput(_library, input);
			_library.MouseExited += _hover.Hide;
			_libraryLayer = new LibraryLayer { Name = "LibraryLayer" };
			_library.AddChild(_libraryLayer);
			_library.MoveChild(_libraryLayer, 0);
			_lounge.GuiInput += input => RoomInput(_lounge, input);
			_lounge.MouseExited += _hover.Hide;
			_basement.GuiInput += input => RoomInput(_basement, input);
			_basement.MouseExited += _hover.Hide;
		_kitchen.GuiInput += input => RoomInput(_kitchen, input);
		_kitchen.MouseExited += _hover.Hide;
		_yard.GuiInput += input => RoomInput(_yard, input);
		_fence.MouseExited += _hover.Hide;
		_yard.MouseExited += _hover.Hide;
			_loungeLayer = new LoungeLayer { Name = "LoungeLayer" };
			_lounge.AddChild(_loungeLayer);
			_lounge.MoveChild(_loungeLayer, 0);
			_prisonLayer = new PrisonLayer { Name = "PrisonLayer" };
			_dungeon.AddChild(_prisonLayer);
			_dungeon.MoveChild(_prisonLayer, 0);
			_basementLayer = new BasementLayer { Name = "BasementLayer" };
			_basement.ClipContents = true;
			_basement.AddChild(_basementLayer);
			_basement.MoveChild(_basementLayer, 0);
			RefreshLounge();
			RefreshPrison();
			SetupRoomSounds();
			var call = GetNode<AudioStreamPlayer>("CassetteCall");
			call.Finished += () => { if (_lounge.Visible && _loungeState.PlayingCall) call.Play(); };
			GetNode<AudioStreamPlayer>("CassetteOther").Finished += UpdateMansionMusic;

		_modal = new Control { Name = "Modal", Size = Size, Visible = false, ZIndex = 100 };
		AddChild(_modal);
		_modal.Hidden += () => _pendingUse = null;
		_modal.GuiInput += input =>
		{
			if (input is InputEventMouseButton { Pressed: true })
			{
				_modal.AcceptEvent();
				_modal.Hide();
			}
		};
		_wheel = new Control { Name = "Wheel", Size = OpeningSector.WheelSize, MouseFilter = MouseFilterEnum.Ignore };
		_modal.AddChild(_wheel);
		_bag = new Panel { Name = "Bag",
			MouseFilter = MouseFilterEnum.Stop };
		_modal.AddChild(_bag);
		var style = new StyleBoxFlat { BgColor = new Color("20163cf7"), BorderColor = new Color("c29cfa") };
		style.SetBorderWidthAll(5);
		style.SetCornerRadiusAll(30);
		_bag.AddThemeStyleboxOverride("panel", style);
		_contents = Caption(_bag, 14, 34);
		_contents.Name = "Contents";
		_contents.HorizontalAlignment = HorizontalAlignment.Left;
		_contents.Size = new Vector2(460, 54);
		_contents.Position = new Vector2(32, 14);
		var itemName = Caption(_bag, 14, 34);
		itemName.Name = "ItemName";
		itemName.HorizontalAlignment = HorizontalAlignment.Right;
		itemName.Size = new Vector2(192, 54);
		itemName.Position = new Vector2(496, 14);
		itemName.AddThemeColorOverride("font_color", new Color("ffcf16"));
		_inventory = new InventoryGrid(_bag, itemName);
		_inventory.ItemSelected += SelectItem;
		_detach = MakeButton(_bag, "Detach", 30, 344, 320, 60, () =>
		{
			_entrance.Mail.Apply("detach", _active);
			RefreshYard();
			ShowInventory();
		});
		_detach.Text = TextFor("yard.detach");
		_stamp = MakeButton(_bag, "Stamp", 370, 344, 320, 60, () =>
		{
			_entrance.Mail.AffixStamp(_active);
			ShowInventory();
		});
		_stamp.Text = TextFor("yard.stamp");
	}

	private readonly DialogueSlots _dialogues = new(ProjectSettings.GlobalizePath("user://"));
	private DialogueSettings? _settings;
	private void OpenEdDialogue()
	{
		if (OpenPanel() is not { } panel) return;
		panel.Talk(_dialogues, EdContext, OnEdTurn, Ed);
		void FitFacade()
		{
			// Outer edges of the front terrace in room_01.png.
			var map = _yard.Projection();
			var origin = (Size.X - _yard.Size.X) / 2 + map.Left;
			panel.OffsetLeft = origin + 210 * map.Scale;
			panel.OffsetRight = origin + 1444 * map.Scale;
		}
		FitFacade();
		_yard.Resized += FitFacade;
		panel.TreeExiting += () => _yard.Resized -= FitFacade;
	}

	private DialoguePanel? OpenPanel(bool options = false)
	{
		if (!options && (!CanInteract || _playing)) return null;
		if (!options) CancelCommand();
		_dialoguePanel = new DialoguePanel { Name = "Dialogue", ZIndex = 110 };
		AddChild(_dialoguePanel);
		_dialoguePanel.Closed += () => _dialoguePanel = null;
		_dialoguePanel.Setup(TextFor, _settings ??= DialogueSettings.Load());
		return _dialoguePanel;
	}

	private void ShowInventory()
	{
		_wheel.Hide();
		var items = _entrance.Bag(_active).Concat(_kitchenState.Bag(_active))
			.Concat(_loungeState.Bag(_active)).Concat(_prisonState.Bag(_active));
		if (_pendingUse is { } target)
		{
			var candidates = items.Where(id => id != target.Id).ToArray();
			items = candidates;
			_contents.Text = candidates.Length == 0 ? TextFor("inventory.noOtherItem")
				: string.Format(TextFor("inventory.useWith"), TextFor($"kitchen.{target.Id}"));
		}
		else _contents.Text = string.Format(TextFor("inventory.title"), TextFor(_team[_active]));
		_contents.AddThemeFontSizeOverride("font_size", _pendingUse.HasValue ? 26 : 34);
		_inventory.Refresh(items, InventoryText);
		_detach.Visible = !_pendingUse.HasValue && !_kitchen.Visible && _entrance.Mail.CanDetach(_active);
		_stamp.Visible = !_pendingUse.HasValue && !_kitchen.Visible && _entrance.Mail.CanStamp(_active);
		_bag.Size = new Vector2(720, _detach.Visible || _stamp.Visible ? 424 : 354);
		_bag.Position = (_modal.Size - _bag.Size) / 2;
		_bag.Show();
		_modal.Show();
	}

	private Vector2 _wheelCenter, _wheelPoint;

	private void ShowContext(Vector2 center)
	{
		var room = CurrentRoom;
		_wheelPoint = room.GetTransform().AffineInverse() * center;
		var hit = HitTest(room, _wheelPoint, out _);
		string[] verbs = hit is not { } target ? [] : target.Id == EdProfile.Id
			? _entrance.Mail.ParcelOwner == _active ? ["talk", "give"] : ["talk"]
				: room == _hall ? HallChoices(target.Id)
				: room == _kitchen ? KitchenChoices(target.Id)
				: room == _library || room == _lounge || room == _dungeon || room == _basement ? RoomChoices(room, target.Id)
			: target.Id == "sign" ? ["read"]
			: target.Id == "door" && _entrance.DoorOpen ? ["enter", "close", "inspect"]
			: _entrance.Choices(target.Id, _active).ToArray();
		_wheelCenter = center;
		ResetWheel();
		int count = verbs.Length + 3;
#if DEBUG
		if (_testMode && OS.IsDebugBuild())
		{
			count += 2;
			AddSector("chest", count - 4, count, TextFor("test.chest"), () => ShowTestList(false));
			AddSector("teleport", count - 3, count, TextFor("test.teleport"), () => ShowTestList(true));
		}
#endif
		AddSector("inventory", 0, count, TextFor("inventory"), ShowInventory);
		for (int i = 0; i < verbs.Length; i++)
		{
			string verb = verbs[i];
			var label = verb == "read" ? verb : $"yard.{verb}";
			AddSector(verb, i + 1, count, TextFor(label), () => Choose(hit!.Value, verb));
		}
		AddSector("switch", count - 2, count, TextFor("menu.switch"), ShowParty);
		AddSector("options", count - 1, count, TextFor("menu.options"), ShowOptions);
	}

	private void ShowParty()
	{
		ResetWheel();
		int index = 0;
		for (int i = 0; i < PartySize; i++)
		{
			if (i == _active) continue;
			int slot = i;
			var id = _team[i];
			AddSector(id, index++, PartySize - 1, TextFor(id), () =>
			{
				_modal.Hide();
				Activate(slot);
			}, GD.Load<Texture2D>($"res://assets/sprites/{id}/parts/head.png"));
		}
	}

	private void AddSector(string verb, int index, int count, string label, Action choose, Texture2D? portrait = null)
	{
		var button = new OpeningSector(verb, index, count, portrait) { TooltipText = label };
		button.Pressed += () =>
		{
			if (button.IsVisibleInTree()) choose();
		};
		_wheel.AddChild(button);
	}

	private void ResetWheel()
	{
		foreach (Node child in _wheel.GetChildren())
		{
			_wheel.RemoveChild(child);
			child.QueueFree();
		}

		_wheel.Position = (_wheelCenter - _wheel.Size / 2).Clamp(Vector2.One * 12, Size - _wheel.Size - Vector2.One * 12);
		_bag.Hide();
		_wheel.Show();
		_modal.Show();
	}

	private bool CanInteract => !_forcedCapture && (_kitchenEd == null || _pursuer != null) && !_menu.Visible && _stage == OpeningStage.Room && !_interior.Visible
		&& !_modal.Visible && !_exiting && _dialoguePanel == null;

	private YardDetails? HitTest(RoomView room, Vector2 point, out Vector2? yardPoint)
	{
		yardPoint = null;
		if (room == _fence)
		{
			if (OpeningFence.Sign.HasPoint(point)) return new("sign", OpeningFence.Sign.GetCenter());
			if (OpeningFence.IsExit(point)) return new("exit", point);
			return null;
		}
		if (!room.Projection().TryMapClick(point.X, point.Y, out var x, out var y)) return null;
		yardPoint = new Vector2(x, y);
			if (room == _dungeon) return PrisonLayer.Hit(yardPoint.Value, _prisonState);
			if (room == _library) return _libraryLayer.Hit(yardPoint.Value);
			if (room == _lounge) return LoungeLayer.Hit(yardPoint.Value, _loungeState);
			if (room == _basement) return BasementLayer.Hit(yardPoint.Value, _prisonState);
		if (room == _hall) return HallLayer.Hit(yardPoint.Value);
		if (room == _kitchen) return KitchenLayer.Hit(yardPoint.Value, _kitchenState);
		if (_visitPhase == VisitPhase.Waiting && _ed != null &&
			new Rect2(EdDoor.X - 42, EdDoor.Y - 178, 84, 175).HasPoint(yardPoint.Value))
			return new(EdProfile.Id, EdDoor, EdDoor + new Vector2(62, 0));
		return YardDetails.Hit(yardPoint.Value, _entrance);
	}

	private bool HandleRoomTouch(InputEvent input)
	{
		// Intercept only room touches; ordinary HUD and modal controls retain mouse emulation.
		if (input is InputEventScreenTouch touch)
		{
			if (touch.Pressed)
			{
				_ignoreRelease = false;
				if (_touchIndex >= 0)
				{
					_touchConsumed = true;
					GetViewport().SetInputAsHandled();
					return true;
				}
				if (!CanInteract) return false;
				if (touch.DoubleTap && _yard.Visible && !_playing)
				{
					SetYardOverview(!_yardOverview);
					_touchIndex = touch.Index;
					_touchConsumed = true;
					GetViewport().SetInputAsHandled();
					return true;
				}
				var point = MakeCanvasPositionLocal(touch.Position);
				var room = CurrentRoom;
				if (!new Rect2(Vector2.Zero, room.Size).HasPoint(room.GetTransform().AffineInverse() * point)) return false;
				_touchIndex = touch.Index;
				_touchOrigin = point;
				_touchRoom = room;
				_touchTime = 0;
				_touchConsumed = false;
			}
			else
			{
				if (touch.Index != _touchIndex)
				{
					if (_touchIndex < 0) return false;
					GetViewport().SetInputAsHandled();
					return true;
				}
				var room = _touchRoom;
				var point = MakeCanvasPositionLocal(touch.Position);
				bool tap = !touch.Canceled && !_touchConsumed && CanInteract && room?.Visible == true
					&& point.DistanceTo(_touchOrigin) <= 24;
				_touchIndex = -1;
				_touchRoom = null;
				_ignoreRelease = true;
				if (tap && room != null)
					RoomInput(room, new InputEventMouseButton { Pressed = true, ButtonIndex = MouseButton.Left, Position = room.GetTransform().AffineInverse() * point });
			}
			GetViewport().SetInputAsHandled();
			return true;
		}
		if (input is InputEventScreenDrag drag && _touchIndex >= 0)
		{
			if (drag.Index != _touchIndex || MakeCanvasPositionLocal(drag.Position).DistanceTo(_touchOrigin) > 24) _touchConsumed = true;
			GetViewport().SetInputAsHandled();
			return true;
		}
		if (input is InputEventMouse { Device: -1 } && (_touchIndex >= 0 || _ignoreRelease && input is InputEventMouseButton { Pressed: false }))
		{
			GetViewport().SetInputAsHandled();
			return true;
		}
		return false;
	}

	private void RoomInput(RoomView room, InputEvent input)
	{
		if (!CanInteract || _playing || !room.Visible || input is not InputEventMouse mouse) return;
		var point = mouse.Position;
		var hit = HitTest(room, point, out var yardPoint);

		if (input is InputEventMouseMotion)
		{
			_hover.Visible = hit.HasValue;
			if (hit is { } hovered)
			{
					_hover.Text = room == _fence ? TextFor(hovered.Id)
						: room == _kitchen ? TextFor($"kitchen.{hovered.Id}")
						: room == _library || room == _lounge ? TextFor($"lounge.{hovered.Id}")
						: room == _dungeon ? TextFor($"dungeon.{hovered.Id}")
						: room == _basement ? TextFor($"basement.{hovered.Id}") : TextFor($"yard.{hovered.Id}");
				_hover.Position = (room.GetTransform() * point - new Vector2(160, 68)).Clamp(Vector2.Zero, Size - _hover.Size);
			}
			return;
		}
		if (input is not InputEventMouseButton { Pressed: true } click) return;
		if (room == _yard && click.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp)
		{
			SetYardOverview(click.ButtonIndex == MouseButton.WheelDown);
			room.AcceptEvent();
			return;
		}
		// The first press may have already switched rooms under the pointer.
		if (click.DoubleClick)
		{
			room.AcceptEvent();
			return;
		}
		if (click.ButtonIndex == MouseButton.Left && room == _yard && hit is { Id: "mat" or "key" } prop)
			Choose(prop, prop.Id == "key" ? "take" : _entrance.Lifted ? "inspect" : "turn");
		else if (click.ButtonIndex == MouseButton.Left && (room == _dungeon || room == _library || room == _lounge || room == _basement))
		{
			if (room == _library && hit is { Id: "panel" } panel)
			{
				CancelCommand();
				WalkRoom(room, panel.Feet, null);
			}
			else if (hit is { } item) Choose(item, item.Id is "loungeDoor" or "libraryDoor" or "returnDoor" ? "enter" : RoomChoices(room, item.Id)[0]);
			else if (yardPoint is { } ground && room.IsGround(point))
			{
				CancelCommand();
				_party[_active].TryMoveInRoom(ground.Clamp(new Vector2(80, 690), new Vector2(1450, 980)));
			}
		}
		else if (click.ButtonIndex == MouseButton.Left && room == _hall)
		{
			if (hit is { } item) Choose(item, item.Id is "kitchen" or "lounge" ? "enter" : HallDefault(item.Id));
			else if (yardPoint is { } floor && room.IsGround(point))
			{
				CancelCommand();
				WalkHall(floor.Clamp(new Vector2(80, 700), new Vector2(1456, 990)), null);
			}
		}
		else if (click.ButtonIndex == MouseButton.Left && room == _kitchen)
		{
			if (hit is { } item) Choose(item, item.Id == "kitchenDoor" ? "enter" : KitchenDefault(item.Id));
			else if (yardPoint is { } floor && room.IsGround(point))
			{
				CancelCommand();
				WalkKitchen(floor.Clamp(new Vector2(90, 690), new Vector2(1450, 980)), null);
			}
		}
		else if (click.ButtonIndex == MouseButton.Left && hit is { Id: "door" } door && _entrance.DoorOpen)
			Choose(door, "enter");
		else if (click.ButtonIndex == MouseButton.Left && hit?.Id is "exit" or "back")
		{
			CancelCommand();
			_hover.Hide();
			if (room == _fence)
			{
				_exiting = _party[_active].TryMoveTo(OpeningFence.FenceFeet);
				if (_exiting) _arrival = CrossGate;
			}
			else
			{
				var gate = OpeningFence.YardFeet;
				if (!room.Projection().TryMapClick(gate.X, gate.Y, out var gx, out var gy)) return;
				_exiting = true;
				Approach(new(gx, gy), CrossGate);
			}
		}
		else if (click.ButtonIndex == MouseButton.Left && !hit.HasValue && yardPoint is { } lawnPoint &&
			YardPath.TryLawn(lawnPoint, out var feet))
		{
			CancelCommand();
			Approach(feet, null);
		}
		else if (click.ButtonIndex == MouseButton.Left && !hit.HasValue && room == _fence && room.IsGround(point))
		{
			CancelCommand();
			var destination = point.Clamp(new Vector2(55, 810), new Vector2(1765, 996));
			_party[_active].TryMoveTo(destination);
		}
		else return;
		room.AcceptEvent();
	}

	private void CrossGate()
	{
		_exiting = false;
		bool entering = _fence.Visible;
		if (_yardOverview) SetYardOverview(false);
		var room = entering ? _yard : _fence;
		MoveThrough(room, entering ? OpeningFence.YardFeet : OpeningFence.FenceFeet,
			entering ? Orientation.Left : Orientation.Right);
	}

	private void MoveThrough(RoomView room, Vector2 feet, Orientation facing)
	{
		var actor = _party[_active];
		if ((room == _hall || room == _kitchen) && _ednaSeconds == null) StartEdna(300);
		actor.Reparent(room.GetNode<Node2D>("Party"), false);
		Place(actor, room, feet, facing);
		Activate(_active);
	}

	private void Activate(int slot, bool updateAmbience = true)
	{
		if (!CanInteract || (_pursuer != null && slot != _active)) return;
		if (_stage == OpeningStage.Room && (_arrival != null || _playing || _speaker != null))
			CancelCommand();
		_hover.Hide();
		_selectedItem = null;
		_active = slot;
		_fence.Visible = _fence.IsAncestorOf(_party[slot]);
		_hall.Visible = _hall.IsAncestorOf(_party[slot]);
		_kitchen.Visible = _kitchen.IsAncestorOf(_party[slot]);
		_dungeon.Visible = _dungeon.IsAncestorOf(_party[slot]);
		_library.Visible = _library.IsAncestorOf(_party[slot]);
		_lounge.Visible = _lounge.IsAncestorOf(_party[slot]);
		_basement.Visible = _basement.IsAncestorOf(_party[slot]);
		HangUp();
		RefreshLounge();
		SyncRadio();
		if (updateAmbience)
		{
			var exterior = GetNode<AudioStreamPlayer>("Exterior");
			if (Indoors)
			{
				if (exterior.Playing) _exteriorPosition = exterior.GetPlaybackPosition();
				exterior.Stop();
			}
			else if (!exterior.Playing) exterior.Play(_exteriorPosition);
		}
		var call = GetNode<AudioStreamPlayer>("CassetteCall");
		var otherTrack = GetNode<AudioStreamPlayer>("CassetteOther");
		if (_lounge.Visible && _loungeState.PlayerOn)
		{
			if (_loungeState.PlayingCall && !call.Playing && call.Stream is { } recording)
				call.Play((float)(_loungeState.PlaybackSeconds % recording.GetLength()));
			else if (_loungeState.TapeTrack == 44 && !otherTrack.Playing) otherTrack.Play();
		}
		else { call.Stop(); otherTrack.Stop(); }
		UpdateMansionMusic();
		if (_yard.Visible && !_yard.IsAncestorOf(_party[slot]) && _entrance.Mail.LetterInside)
		{
			_entrance.Mail.LeaveGarden();
			RefreshYard();
		}
		_yard.Visible = !_fence.Visible && !_hall.Visible && !_kitchen.Visible && !_dungeon.Visible
			&& !_library.Visible && !_lounge.Visible && !_basement.Visible;
		FollowYard();
	}

	private bool Indoors => _hall.Visible || _kitchen.Visible || _dungeon.Visible || _library.Visible || _lounge.Visible || _basement.Visible;

	private void UpdateMansionMusic()
	{
		var music = GetNode<AudioStreamPlayer>("MansionMusic");
		bool cassette = _lounge.Visible && (_loungeState.PlayingCall || GetNode<AudioStreamPlayer>("CassetteOther").Playing);
		bool audible = Indoors && !cassette;
		music.StreamPaused = !audible;
		if (audible && !music.Playing) music.Play();
	}

	private static Label Caption(Control parent, int y, int size)
	{
		var label = new Label
		{
			Position = new Vector2(0, y), Size = new Vector2(1900, size + 22),
			HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore
		};
		label.AddThemeFontSizeOverride("font_size", size);
		label.AddThemeConstantOverride("outline_size", 7);
		label.AddThemeColorOverride("font_outline_color", new Color("080f24"));
		parent.AddChild(label);
		return label;
	}

	private static Button MakeButton(Control parent, string name, int x, int y, int w, int h, Action pressed)
	{
		var button = new Button
		{
			Name = name, Position = new Vector2(x, y), Size = new Vector2(w, h),
			MouseDefaultCursorShape = CursorShape.PointingHand
		};
		button.AddThemeFontSizeOverride("font_size", 28);
		foreach (var (state, fill, border) in new[]
		{
			("normal", "122040ed", "58668c"), ("hover", "203962", "95ddfb"),
			("pressed", "144951", "ffca70"), ("hover_pressed", "205965", "ffca70"),
			("disabled", "11192abb", "343e55")
		})
		{
			var style = new StyleBoxFlat { BgColor = new Color(fill), BorderColor = new Color(border) };
			style.SetCornerRadiusAll(14);
			style.SetBorderWidthAll(3);
			style.ContentMarginTop = h > 200 ? 420 : 3;
			style.ContentMarginBottom = h > 200 ? 16 : 3;
			button.AddThemeStyleboxOverride(state, style);
		}
		button.Pressed += pressed;
		parent.AddChild(button);
		return button;
	}
}
