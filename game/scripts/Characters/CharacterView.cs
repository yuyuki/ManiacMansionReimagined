#nullable enable
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Characters;

public partial class CharacterView : AnimatedSprite2D
{
	[Export] public Texture2D? WalkSheet { get; set; }
	[Export] public Vector2I Grid { get; set; } = Vector2I.One;
	[Export] public float FramesPerSecond { get; set; } = 10f;
	[Export] public float WalkSpeed { get; set; } = 180f;
	[Export] public Vector2 FeetPivot { get; set; }
	[Export] public bool RemoveWhiteBackground { get; set; }

	private MoveCharacter? _movement;
	private RoomCoordinateMapper _projection;
	private float _groundY;

	public bool Initialize(float startX)
	{
		SetProcess(false);
		if (WalkSheet == null || !float.IsFinite(WalkSpeed) || WalkSpeed <= 0)
		{
			GD.PushError($"{GetPath()} requires a walk sheet and a positive speed.");
			return false;
		}

		var frames = SpriteFramesFactory.CreateWalk(WalkSheet, Grid, FramesPerSecond, RemoveWhiteBackground);
		if (frames == null)
			return false;

		SpriteFrames = frames;
		Animation = SpriteFramesFactory.Walk;
		Stop();
		_movement = new MoveCharacter(startX, WalkSpeed);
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
		if (_movement == null || !_movement.TrySetTarget(_projection, click.X, click.Y))
			return false;

		if (_movement.IsMoving)
		{
			FlipH = _movement.Target < _movement.Position;
			if (!IsPlaying())
				Play(SpriteFramesFactory.Walk);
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
		Stop();
		SetProcess(false);
	}

	private void PlaceAtFeet()
	{
		if (_movement == null)
			return;

		var feet = new Vector2(_projection.ProjectX(_movement.Position), _projection.ProjectY(_groundY));
		Position = feet - FeetPivot * _projection.Scale;
	}
}
