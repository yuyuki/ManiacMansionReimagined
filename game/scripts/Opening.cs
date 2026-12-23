#nullable enable
using System;
using System.Collections.Generic;
using Godot;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening : Control
{
	private static readonly string[] Cast = ["dave", "razor", "bernard", "wendy", "jeff", "michael", "syd"];
	private const int PartySize = 3;
	private readonly List<string> _team = new();
	private readonly Dictionary<string, Button> _cards = new();
	private readonly Dictionary<string, CharacterView> _actors = new();
	private readonly List<Button> _slots = new();
	private readonly List<CharacterView> _party = new(PartySize);
	private Translation _strings = null!;
	private Button _start = null!;
	private Button _language = null!;
	private Label _title = null!;
	private Label _hint = null!;
	private Control _selection = null!;
	private Control _intro = null!;
	private VideoStreamPlayer _video = null!;
	private bool _english;
	private int _active;

	public override void _Ready()
	{
		SetProcess(false);
		ProcessPriority = 1; // Sort after CharacterView has moved the feet.
		_selection = GetNode<Control>("Selection");
		_selection.Hide();
		_intro = GetNode<Control>("Intro");
		_video = GetNode<VideoStreamPlayer>("Intro/Video");
		_strings = LoadLanguage();
		GetViewport().SizeChanged += Fit;
		Fit();
		var skip = MakeButton(_intro, "Skip", 1610, 920, 225, 62, ShowSelection);
		skip.Text = TextFor("skip");
		const string path = "res://assets/Intro/opening.ogv";
		if (ResourceLoader.Exists(path))
		{
			_video.Stream = GD.Load<VideoStream>(path);
			_video.Finished += ShowSelection;
			_video.Play();
		}
		if (!_video.IsPlaying()) ShowSelection();
	}

	public override void _ExitTree() => GetViewport().SizeChanged -= Fit;

	private void Fit()
	{
		var area = GetViewportRect().Size;
		Scale = Vector2.One * Mathf.Min(area.X / Size.X, area.Y / Size.Y);
		Position = (area - Size * Scale) / 2;
	}

	public override void _UnhandledKeyInput(InputEvent @event)
	{
		if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
		if (_intro.Visible && key.Keycode is Key.Escape or Key.Space) ShowSelection();
		else if (_slots.Count == PartySize && key.Keycode is >= Key.Key1 and <= Key.Key3)
			Activate((int)key.Keycode - (int)Key.Key1);
		else return;
		GetViewport().SetInputAsHandled();
	}

	private void ShowSelection()
	{
		if (!_intro.Visible) return;
		_intro.Hide();
		_video.Stop();
		_video.Stream = null;
		_selection.Show();
		_title = Caption(_selection, 83, 55);
		_hint = Caption(_selection, 166, 29);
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
		}
		_start = MakeButton(_selection, "Start", 720, 845, 460, 92, StartGame);
		Refresh();
	}

	private Translation LoadLanguage() =>
		GD.Load<Translation>(_english ? "res://localization/en.text.translation" : "res://localization/fr.text.translation");

	private string TextFor(string key) => _strings.GetMessage($"opening.{key}");

	private void Toggle(string id)
	{
		if (!_team.Remove(id) && _team.Count < PartySize) _team.Add(id);
		Refresh();
	}

	private void Refresh()
	{
		_title.Text = TextFor("title");
		_hint.Text = TextFor("hint");
		_language.Text = TextFor("language");
		_start.Disabled = _team.Count != PartySize;
		_start.Text = $"{TextFor("start")}    {_team.Count} / {PartySize}";
		foreach (var (id, card) in _cards)
		{
			int index = _team.IndexOf(id);
			card.Disabled = index < 0 && _team.Count == PartySize;
			card.SetPressedNoSignal(index >= 0);
			card.Text = index < 0 ? TextFor(id) : $"{index + 1}   {TextFor(id)}";
		}
	}

	private void StartGame()
	{
		if (_team.Count != PartySize || !_selection.Visible) return;
		var yard = GetNode<RoomView>("Yard");
		var field = new Node2D { Name = "Party" };
		yard.AddChild(field);
		var projection = yard.Projection();
		for (int i = 0; i < PartySize; i++)
		{
			int slot = i;
			var id = _team[i];
			var actor = _actors[id];
			actor.Reparent(field, false);
			actor.Name = id;
			if (!projection.TryMapClick(315 + i * 150, 915, out var x, out var y)
				|| !actor.Initialize(x, y, actorScale: yard.ActorScale, walkRate: yard.WalkRate))
				throw new InvalidOperationException($"Missing walk clips for {id}");
			actor.SetProjection(projection);
			_party.Add(actor);
			var button = MakeButton(this, $"Slot{i}", 70 + 250 * i, 42, 235, 68, () => Activate(slot));
			button.Text = $"{i + 1}   {TextFor(id)}";
			button.ToggleMode = true;
			_slots.Add(button);
		}
		UpdateDepth();
		SetProcess(true);
		_selection.Hide();
		_selection.QueueFree();
		_cards.Clear();
		foreach (var id in Cast)
			if (!_team.Contains(id)) _actors.Remove(id);
		Activate(0);
		var help = Caption(this, 55, 25);
		help.Position = new Vector2(915, 55);
		help.Size = new Vector2(940, 48);
		help.Text = TextFor("walk");
		yard.GuiInput += input =>
		{
			if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
				&& click.Position.Y >= 790)
			{
				var feet = click.Position.Clamp(new Vector2(55, 810), new Vector2(1765, 996));
				_party[_active].TryMoveTo(feet);
				yard.AcceptEvent();
			}
		};
	}

	public override void _Process(double delta) => UpdateDepth();

	private void UpdateDepth()
	{
		// Rig parts use relative Z indices 0..9. Give each actor a separate band.
		const int layerCount = 16;
		for (int i = 0; i < _party.Count; i++)
		{
			var actor = _party[i];
			int rank = 0;
			for (int j = 0; j < _party.Count; j++)
			{
				float y = _party[j].Position.Y;
				if (y < actor.Position.Y || (y == actor.Position.Y && j < i)) rank++;
			}
			int z = rank * layerCount;
			if (actor.ZIndex != z) actor.ZIndex = z;
		}
	}

	private void Activate(int slot)
	{
		_active = slot;
		for (int i = 0; i < _slots.Count; i++) _slots[i].SetPressedNoSignal(i == slot);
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
