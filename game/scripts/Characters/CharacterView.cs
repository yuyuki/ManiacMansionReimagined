#nullable enable
using Godot;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Characters;

public partial class CharacterView : Node2D
{
	[Export] public Node2D? Rig { get; set; }
	/// <summary>Room pixels travelled during one complete walk cycle.</summary>
	[Export] public float Stride { get; set; }

	private AnimationPlayer? _player;
	private MoveCharacter? _movement;
	private RoomCoordinateMapper _projection;
	private float _groundY;

	public bool Initialize(float startX)
	{
		SetProcess(false);
		_player = Rig?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
		if (_player == null || !_player.HasAnimation("idle") || !_player.HasAnimation("walk")
			|| !float.IsFinite(Stride) || Stride <= 0)
		{
			GD.PushError($"{GetPath()} requires a rig with idle and walk clips and a positive stride.");
			return false;
		}

		var duration = (float)_player.GetAnimation("walk").Length;
		_movement = new MoveCharacter(startX, Stride / duration);
		_player.Play("idle");
		return true;
	}

	public void SetProjection(RoomCoordinateMapper projection, float groundY)
	{
		_projection = projection;
		_groundY = groundY;
		Scale = Vector2.One * projection.Scale;
		PlaceAtFeet();
	}

	public bool TryMoveTo(Vector2 click)
	{
		if (_movement == null || Rig == null || _player == null
			|| !_movement.TrySetTarget(_projection, click.X, click.Y))
			return false;

		if (_movement.IsMoving)
		{
			Rig.Scale = new Vector2(_movement.Target < _movement.Position ? -1 : 1, 1);
			if (_player.CurrentAnimation != "walk")
			{
				_player.Play("walk");
				_player.Seek(0.175, true);
			}
			SetProcess(true);
		}
		else
		{
			StopWalking();
		}
		return true;
	}

	public override void _Process(double delta)
	{
		if (_movement == null)
			return;

		_movement.Advance((float)delta);
		PlaceAtFeet();
		if (!_movement.IsMoving)
			StopWalking();
	}

	private void StopWalking()
	{
		if (_player != null && _player.CurrentAnimation != "idle")
			_player.Play("idle");
		SetProcess(false);
	}

	private void PlaceAtFeet()
	{
		if (_movement == null)
			return;

		Position = new Vector2(_projection.ProjectX(_movement.Position), _projection.ProjectY(_groundY));
	}
}
