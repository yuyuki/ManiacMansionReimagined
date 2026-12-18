using System;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Application;

/// <summary>Horizontal movement in room pixels, independent of the window size.</summary>
public sealed class MoveCharacter
{
	private const float EdgeMargin = 24f;
	private readonly float _speed;

	public MoveCharacter(float initialX, float speed)
	{
		if (!float.IsFinite(speed) || speed <= 0)
			throw new ArgumentOutOfRangeException(nameof(speed));

		_speed = speed;
		Position = Target = initialX;
	}

	public float Position { get; private set; }
	public float Target { get; private set; }
	public bool IsMoving => Position != Target;

	public bool TrySetTarget(RoomCoordinateMapper room, float clickX, float clickY)
	{
		if (!room.TryMapClick(clickX, clickY, out var x))
			return false;

		var margin = Math.Min(EdgeMargin, room.Width / 2);
		Target = Math.Clamp(x, margin, room.Width - margin);
		return true;
	}

	public void Advance(float seconds)
	{
		if (seconds <= 0 || !IsMoving)
			return;

		var distance = _speed * seconds;
		Position = Position < Target
			? Math.Min(Position + distance, Target)
			: Math.Max(Position - distance, Target);
	}
}
