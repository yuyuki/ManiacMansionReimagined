using System;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Application;

/// <summary>Linear segments in room pixels. Each axis uses its own stride.</summary>
public sealed class MoveCharacter
{
	private const float EdgeMargin = 24f;
	private readonly float _speed;
	private readonly float _depthSpeed;
	private float _startX, _startY;
	private double _elapsed, _duration;
	private readonly float _hopCycle;
	private double _hops;
	private double _firstHopProgress;

	public MoveCharacter(float initialX, float speed) : this(initialX, 0, speed, 0) { }

	public MoveCharacter(float initialX, float initialY, float speed, float depthSpeed)
		: this(initialX, initialY, speed, depthSpeed, 0) { }

	public MoveCharacter(float initialX, float initialY, float speed, float depthSpeed, float hopCycle)
	{
		if (!float.IsFinite(hopCycle) || hopCycle < 0)
			throw new ArgumentOutOfRangeException(nameof(hopCycle));
		_hopCycle = hopCycle;
		if (!float.IsFinite(speed) || speed <= 0)
			throw new ArgumentOutOfRangeException(nameof(speed));
		if (!float.IsFinite(depthSpeed) || depthSpeed < 0)
			throw new ArgumentOutOfRangeException(nameof(depthSpeed));

		_speed = speed;
		_depthSpeed = depthSpeed;
		Position = Target = initialX;
		Y = TargetY = initialY;
	}

	public float Position { get; private set; }
	public float Target { get; private set; }
	public float Y { get; private set; }
	public float TargetY { get; private set; }
	public bool Vertical { get; private set; }
	public bool IsMoving => Position != Target || Y != TargetY || (_hops > 0 && _elapsed < _duration);
	public double HopTime => _hopCycle > 0 ? _elapsed % _hopCycle : 0;

	public bool TrySetTarget(RoomCoordinateMapper room, float clickX, float clickY)
	{
		if (!room.TryMapClick(clickX, clickY, out var x, out var y))
			return false;

		var margin = Math.Min(EdgeMargin, room.Width / 2);
		return TrySetRoomTarget(Math.Clamp(x, margin, room.Width - margin), _depthSpeed > 0 ? y : Y);
	}

	public bool TrySetRoomTarget(float x, float y)
	{
		if (!float.IsFinite(x) || !float.IsFinite(y) || (_depthSpeed == 0 && y != Y))
			return false;
		// Redirection during a hop keeps its height and the remaining flight time.
		var phaseTime = _hops > 0 && IsMoving ? HopTime : 0;
		_startX = Position;
		_startY = Y;
		Target = x;
		TargetY = y;
		var dx = Math.Abs(x - Position);
		var dy = Math.Abs(y - Y);
		if (dx != dy) Vertical = dy > dx;
		// Freeze the axis for this segment, even on the last fractional step.
		_duration = Vertical ? dy / _depthSpeed : dx / _speed;
		// Finish on a landing even for very short scripted segments.
		_hops = _hopCycle > 0 ? Math.Ceiling(_duration / _hopCycle) : 0;
		if (_hops > 0)
		{
			_firstHopProgress = FlightProgress(phaseTime / _hopCycle);
			_hops = Math.Ceiling(_duration / _hopCycle + _firstHopProgress);
			_duration = _hops * _hopCycle;
		}
		_elapsed = phaseTime;
		return true;
	}

	// Compression and landing occupy the first and last 12% of the clip.
	private static double FlightProgress(double phase) => Math.Clamp((phase - 0.12) / 0.76, 0, 1);

	public void Stop()
	{
		_hops = 0;
		Target = Position;
		TargetY = Y;
	}

	public void Advance(float seconds)
	{
		if (!float.IsFinite(seconds) || seconds <= 0 || !IsMoving)
			return;

		_elapsed += seconds;
		if (_elapsed >= _duration)
		{
			Position = Target;
			Y = TargetY;
			return;
		}
		var fraction = (float)(_elapsed / _duration);
		if (_hops > 0)
		{
			var cycles = _elapsed / _hopCycle;
			var completed = Math.Floor(cycles);
			var progress = completed + FlightProgress(cycles - completed);
			fraction = (float)((progress - _firstHopProgress) / (_hops - _firstHopProgress));
		}
		Position = _startX + (Target - _startX) * fraction;
		Y = _startY + (TargetY - _startY) * fraction;
	}
}
