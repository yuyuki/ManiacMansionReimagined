#nullable enable
using System;
using Godot;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Animations;

/// <summary>F6 follows four long segments. A click interrupts the route, Space resumes it.</summary>
public partial class DepthWalkDemo : Node2D
{
	private static readonly Vector2[] Route =
	[
		new(625, 870), new(625, 545), new(1275, 545), new(625, 545)
	];
	private CharacterView _actor = null!;
	private CharacterView _bernard = null!;
	private int _index;
	private int _next;
	private double _pause;
	private bool _manual;

	public override void _Ready()
	{
		_bernard = GetNode<CharacterView>("Bernard");
		_actor = _bernard;
		var cast = Array.Exists(OS.GetCmdlineUserArgs(), arg => arg == "--verify-depth-cast");
		var verify = cast || Array.Exists(OS.GetCmdlineUserArgs(), arg => arg == "--verify-depth");
		SetProcess(false);
		try
		{
			Check(_actor.Initialize(625, 545), "initialize");
			Layout();
			if (verify)
			{
				Verify();
				GD.Print("BernardDepth: OK");
				if (cast)
				{
					for (int i = 0; i < ExpressionDemo.Cast.Length; i++)
					{
						SelectActor(i);
						VerifyActor(ExpressionDemo.Cast[i]);
					}
					GD.Print("DepthCast: OK");
				}
				GetTree().Quit();
				return;
			}
			GetViewport().SizeChanged += Layout;
			SetProcess(true);
		}
		catch (Exception exception)
		{
			GD.PushError($"DepthWalk/{ExpressionDemo.Cast[_index]}: {exception}");
			if (verify) GetTree().Quit(1);
		}
	}

	private void SelectActor(int index)
	{
		_actor.CancelPlayback();
		_actor.Hide();
		if (_actor != _bernard) _actor.QueueFree();
		_index = index;
		var id = ExpressionDemo.Cast[index];
		if (index == 0)
		{
			_actor = _bernard;
			_actor.Show();
		}
		else
		{
			var rig = GD.Load<PackedScene>($"res://assets/sprites/{id}/{id}.tscn").Instantiate<Node2D>();
			_actor = new CharacterView { Rig = rig, Stride = rig.GetMeta("walk_stride", 0f).AsSingle() };
			_actor.AddChild(rig);
			AddChild(_actor);
		}
		Check(_actor.Initialize(625, 545), id);
		_next = 0;
		_pause = 0;
		_manual = false;
		Layout();
	}

	public override void _ExitTree()
	{
		if (IsProcessing()) GetViewport().SizeChanged -= Layout;
	}

	private void Layout()
	{
		var size = GetViewportRect().Size;
		var room = RoomCoordinateMapper.Fit(size.X, size.Y, 1900, 1024);
		_actor.SetProjection(room);
		var title = GetNode<Label>("Title");
		title.Position = new Vector2(room.ProjectX(40), room.ProjectY(32));
		title.Scale = Vector2.One * room.Scale;
		var name = _index == 0 ? _bernard.Name : _actor.Rig!.Name;
		title.Text = $"◀   {_index + 1} / {ExpressionDemo.Cast.Length}    {name}   ▶";
		QueueRedraw();
	}

	public override void _Draw()
	{
		var size = GetViewportRect().Size;
		var room = RoomCoordinateMapper.Fit(size.X, size.Y, 1900, 1024);
		DrawRect(new Rect2(Vector2.Zero, size), new Color("223043"));
		for (int y = 0; y < 1024; y += 32)
			DrawLine(new Vector2(room.Left, room.ProjectY(y)), new Vector2(room.ProjectX(1900), room.ProjectY(y)),
				new Color("36475a"));
		foreach (var point in Route)
			DrawCircle(new Vector2(room.ProjectX(point.X), room.ProjectY(point.Y)), 6 * room.Scale, Colors.Gold);
	}

	public override void _Process(double delta)
	{
		if (_manual || _actor.IsMoving) return;
		_pause += delta;
		if (_pause < 0.8) return;
		_pause = 0;
		if (!_actor.TryMoveInRoom(Route[_next])) GD.PushError("DepthWalk: rejected segment");
		_next = (_next + 1) % Route.Length;
	}

	public override void _UnhandledInput(InputEvent input)
	{
		if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Left or Key.Right } key)
		{
			var count = ExpressionDemo.Cast.Length;
			SelectActor((_index + (key.Keycode == Key.Right ? 1 : -1) + count) % count);
			GetViewport().SetInputAsHandled();
			return;
		}
		if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
			&& _actor.TryMoveTo(click.Position))
			_manual = true;
		if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Space })
		{
			_actor.CancelPlayback();
			_manual = false;
			_pause = 0;
		}
	}

	private void VerifyActor(string id)
	{
		var rig = _actor.Rig!;
		var player = rig.GetNode<AnimationPlayer>("AnimationPlayer");
		var hops = id.EndsWith("_tentacle", StringComparison.Ordinal);
		var room = RoomCoordinateMapper.Fit(1900, 1024, 1900, 1024);
		Check(_actor.Initialize(460, 125), "reset");
		_actor.SetProjection(room);
		var otherRig = GD.Load<PackedScene>($"res://assets/sprites/{id}/{id}.tscn").Instantiate<Node2D>();
		var other = new CharacterView { Rig = otherRig, Stride = _actor.Stride };
		other.AddChild(otherRig);
		AddChild(other);
		Check(other.Initialize(1200, 800), "second instance");
		other.SetProjection(room);
		Check(other.TryMoveInRoom(new Vector2(1200, 300)), "independent second route");
		var otherPlayer = otherRig.GetNode<AnimationPlayer>("AnimationPlayer");
		var step = otherPlayer.CurrentAnimationLength * 0.3;
		other._Process(step);
		if (!hops) otherPlayer.Advance(step);
		var otherPosition = other.Position;
		var otherTime = otherPlayer.CurrentAnimationPosition;
		var otherArt = otherRig.GetNode<Node2D>(hops ? "HopBack" : "WalkBack");
		var otherPose = otherArt is Polygon2D meshCopy ? meshCopy.Polygon[Sole(meshCopy, 0)] : otherArt.Position;
		if (hops) VerifyHopReversal(rig, player);
		else VerifySupports(rig, player);
		Check(_actor.Initialize(460, 125), "restore scripted start");
		_actor.SetProjection(room);
		foreach (var (target, suffix, node, sign) in new[]
			{
				(new Vector2(460, 144), "_front", "Front", 1),
				(new Vector2(460, 125), "_back", "Back", -1),
				(new Vector2(850, 125), "", "Right", 1),
				(new Vector2(460, 125), "", "Right", -1)
			})
		{
			Check(_actor.TryMoveInRoom(target) && player.CurrentAnimation == "walk" + suffix, "orientation");
			var duration = player.CurrentAnimationLength;
			if (suffix == "") Check(Mathf.Sign(rig.Transform.X.X) == sign, "profile mirror");
			if (hops)
			{
				var art = rig.GetNode<Sprite2D>("Hop" + node);
				var start = _actor.Position;
				_actor._Process(duration * 0.06);
				Check(art.Visible && art.Position.Y == 0 && _actor.Position == start, "planted compression");
				_actor._Process(duration * 0.44);
				Check(art.Position.Y < 0 && _actor.Position != start && player.CurrentAnimation == "walk" + suffix,
					"airborne in travel direction");
			}
			else if (suffix != "")
			{
				var mesh = rig.GetNode<Polygon2D>("Walk" + node);
				Check(mesh.Visible && mesh.Polygon.Length > 0 && !rig.GetNode<Node2D>("Skeleton").Visible, "mesh");
			}
			_actor._Process(10);
			Check(!_actor.IsMoving && _actor.Position == target && player.CurrentAnimation == "idle" + suffix,
				"exact arrival and stable idle");
			if (hops) Check(!rig.GetNode<Sprite2D>("Hop" + node).Visible, "landing");
		}
		if (id == "purple_tentacle")
		{
			Check(_actor.Initialize(47, 57), "Purple reset");
			_actor.SetProjection(room);
			Check(_actor.TryMoveInRoom(new Vector2(45, 66)) && player.CurrentAnimation == "walk_front", "Purple down");
			_actor._Process(1);
			Check(_actor.Position == new Vector2(45, 66) && _actor.TryMoveInRoom(new Vector2(12, 66))
				&& player.CurrentAnimation == "walk" && rig.Transform.X.X < 0, "Purple left");
			_actor._Process(1);
			Check(_actor.Position == new Vector2(12, 66), "Purple arrival");
		}
		Check(_actor.TryMoveInRoom(_actor.Position + new Vector2(0, 200)), "repeat");
		_actor._Process(0.25);
		var stopped = _actor.Position;
		var line = _actor.BeginDialogue("…");
		Check(line != null && !_actor.IsMoving && player.CurrentAnimation == "speak_front", "interrupt");
		_actor.EndDialogue(line!);
		_actor._Process(1);
		Check(_actor.Position == stopped && player.CurrentAnimation == "idle_front", "dialogue keeps anchor");
		var pose = otherArt is Polygon2D meshAfter ? meshAfter.Polygon[Sole(meshAfter, 0)] : otherArt.Position;
		Check(other.IsMoving && other.Position == otherPosition && otherArt.Visible && pose == otherPose
			&& otherPlayer.CurrentAnimation == "walk_back" && otherPlayer.CurrentAnimationPosition == otherTime,
			"second route, player and artwork unchanged");
		other._Process(20);
		Check(other.Position == new Vector2(1200, 300) && _actor.Position == stopped && !_actor.IsMoving,
			"independent arrival");
		other.QueueFree();
		GD.Print($"DepthCast: {id} OK");
	}

	private static int Sole(Polygon2D mesh, int side)
	{
		// Bernard also has arm strips. Find the bottom row in each UV half.
		var uv = mesh.UV;
		var start = side * (uv.Length / 2);
		var candidate = start;
		for (int i = start + 1; i < start + uv.Length / 2; i++)
			if (uv[i].Y > uv[candidate].Y) candidate = i;
		return candidate;
	}

	private void VerifySupports(Node2D rig, AnimationPlayer player)
	{
		var stride = rig.GetMeta("depth_stride").AsSingle();
		foreach (var sign in new[] { 1, -1 })
		{
			Check(_actor.TryMoveInRoom(_actor.Position + new Vector2(0, sign * 3 * stride)), "long segment");
			var mesh = rig.GetNode<Polygon2D>(sign == 1 ? "WalkFront" : "WalkBack");
			Check(mesh.Visible && mesh.Polygon.Length > 0, "support geometry");
			player.Seek(0, true);
			var step = player.CurrentAnimationLength / 8;
			for (int side = 0; side < 2; side++)
			{
				var sole = Sole(mesh, side);
				var contact = mesh.ToGlobal(mesh.Polygon[sole]);
				var start = _actor.Position;
				for (int sample = 1; sample <= 4; sample++)
				{
					_actor._Process(step);
					player.Advance(step);
					Check(mesh.ToGlobal(mesh.Polygon[sole]).DistanceTo(contact) < 0.05f,
						$"support {sign}/{side}/{sample} stays planted");
				}
				Check(Mathf.Abs(_actor.Position.Y - start.Y - sign * stride / 2) < 0.05f, "half stride travelled");
			}
			_actor._Process(10);
		}
	}

	private void VerifyHopReversal(Node2D rig, AnimationPlayer player)
	{
		var start = _actor.Position;
		Check(_actor.TryMoveInRoom(start + new Vector2(300, 0)), "start hop");
		var art = rig.GetNode<Sprite2D>("HopRight");
		var cycle = player.CurrentAnimationLength;
		_actor._Process(cycle * 0.35);
		var position = _actor.Position;
		var height = art.Position.Y;
		var time = player.CurrentAnimationPosition;
		Check(height < 0 && time > 0 && position.X > start.X, "ascending hop");
		Check(_actor.TryMoveInRoom(start) && rig.Transform.X.X < 0 && _actor.Position == position
			&& art.Visible && Mathf.IsEqualApprox(art.Position.Y, height)
			&& Mathf.IsEqualApprox(player.CurrentAnimationPosition, time), "reverse preserves height and phase");
		_actor._Process(cycle * 0.15);
		Check(art.Position.Y < height && _actor.Position.X < position.X, "continue to apex while returning");
		_actor._Process(10);
		Check(_actor.Position == start && !_actor.IsMoving && !art.Visible, "reversed hop lands");
	}

	private void Verify()
	{
		var room = RoomCoordinateMapper.Fit(1900, 1024, 1900, 1024);
		var player = _actor.GetNode<AnimationPlayer>("Rig/AnimationPlayer");
		Check(_actor.Initialize(460, 125), "reset");
		_actor.SetProjection(room);
		foreach (var (y, direction, node, sole, sign) in new[]
				 { (144, "front", "WalkFront", 26, 1), (125, "back", "WalkBack", 26, -1) })
		{
			Check(_actor.TryMoveInRoom(new Vector2(460, y)) &&
				player.CurrentAnimation == "walk_" + direction, "depth orientation");
			var mesh = _actor.GetNode<Polygon2D>("Rig/" + node);
			Check(mesh.Visible && mesh.Polygon.Length > sole && !_actor.GetNode<Node2D>("Rig/Skeleton").Visible,
				"depth mesh");
			player.Seek(0, true);
			var contact = mesh.Polygon[sole].Y;
			player.Seek(0.5, true);
			Check(Mathf.IsEqualApprox((contact - mesh.Polygon[sole].Y) * mesh.Scale.Y, sign * 46.08f),
				"support cancels half a stride");
			_actor._Process(1);
			Check(_actor.Position == new Vector2(460, y) && player.CurrentAnimation == "idle_" + direction
				&& !mesh.Visible, "exact arrival and stable idle");
		}
		Check(_actor.TryMoveInRoom(new Vector2(560, 225)) && player.CurrentAnimation == "walk_front",
			"tie preserves vertical axis");
		_actor._Process(0.25);
		var before = _actor.Position;
		Check(_actor.TryMoveTo(new Vector2(before.X, 5)) && player.CurrentAnimation == "walk_back", "reverse");
		_actor.SetProjection(RoomCoordinateMapper.Fit(950, 512, 1900, 1024));
		Check(_actor.Position.IsEqualApprox(before / 2), "resize");
		_actor.CancelPlayback();
		_actor._Process(1);
		Check(!_actor.IsMoving && _actor.Position.IsEqualApprox(before / 2), "cancel");
		Check(_actor.PlayClip("idle", Orientation.Left, AnimationPriority.Idle, ClipFallback.Refuse)
			== ClipRequestResult.Played && _actor.Position.IsEqualApprox(before / 2), "look without movement");
	}

	private static void Check(bool success, string scenario)
	{
		if (!success) throw new InvalidOperationException(scenario);
	}
}
