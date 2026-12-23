#nullable enable
using Godot;
using ManiacMansionReimagined.Animations;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined.Characters;

public partial class CharacterView : Node2D
{
	[Export] public Node2D? Rig { get; set; }
	/// <summary>Room pixels travelled during one complete walk cycle.</summary>
	[Export] public float Stride { get; set; }

	private AnimationPlayer? _player;
	private ClipPlayback? _playback;
	private MoveCharacter? _movement;
	private RoomCoordinateMapper _projection;
	private float _groundY;
	private float _walkSpeed;
	private bool _subscribed;
	// Each opening owns a distinct handle, even for an immediately repeated line.
	public sealed record DialogueLine(string Text);
	public DialogueLine? CurrentLine { get; private set; }

	private void ResetReader()
	{
		SetProcess(false);
		DisconnectPlayer();
		_player?.Stop();
		CurrentLine = null;
		_playback = null;
		_movement = null;
		_player = Rig?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
	}

	/// <summary>Display a rig at a fixed anchor, without requiring a walking cycle.</summary>
	public bool InitializeStationary(Orientation orientation)
	{
		ResetReader();
		if (_player == null) return false;
		var catalog = RigClips.Read(_player);
		if (!catalog.Supports("idle", orientation)) return false;
		_playback = new ClipPlayback(catalog, orientation, IsAvailable);
		ConnectPlayer();
		ApplyClip(null);
		return true;
	}

	public bool Initialize(float startX, ClipCatalog? catalog = null)
	{
		ResetReader();
		if (_player == null || !_player.HasAnimation("idle") || !_player.HasAnimation("walk")
			|| !float.IsFinite(Stride) || Stride <= 0)
		{
			GD.PushError($"{GetPath()} requires a rig with idle and walk clips and a positive stride.");
			return false;
		}

		var idleDuration = (float)_player.GetAnimation("idle").Length;
		var walkDuration = (float)_player.GetAnimation("walk").Length;
		if (!float.IsFinite(idleDuration) || idleDuration <= 0 || !float.IsFinite(walkDuration) || walkDuration <= 0
			|| !float.IsFinite(Stride / walkDuration) || Stride / walkDuration <= 0)
		{
			GD.PushError($"{GetPath()} requires positive, finite clip durations and walking speed.");
			return false;
		}
		catalog ??= RigClips.Read(_player);
		foreach (var direction in new[] { Orientation.Right, Orientation.Left })
		{
			if (catalog.Find("idle", direction) is not { Loop: true } idle || !IsAvailable(idle)
				|| catalog.Find("walk", direction) is not { Loop: true } walk || !IsAvailable(walk)
				|| !Mathf.IsEqualApprox(walk.Duration, walkDuration))
			{
				GD.PushError($"{GetPath()} requires valid idle and walk clips for {direction}.");
				return false;
			}
		}

		_walkSpeed = Stride / walkDuration;
		_movement = new MoveCharacter(startX, _walkSpeed);
		_playback = new ClipPlayback(catalog, Orientation.Right, IsAvailable);
		ConnectPlayer();
		ApplyClip(null);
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
		if (_movement == null || _playback == null || _playback.Priority > AnimationPriority.Walk
			|| !_movement.TrySetTarget(_projection, click.X, click.Y))
			return false;

		if (_movement.IsMoving)
		{
			var orientation = _movement.Target < _movement.Position ? Orientation.Left : Orientation.Right;
			if (PlayClip("walk", orientation, AnimationPriority.Walk, ClipFallback.Refuse) == ClipRequestResult.Played)
				SetProcess(true);
			else
			{
				StopMovement();
				return false;
			}
		}
		else
		{
			CancelPlayback();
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
			CancelPlayback();
	}

	/// <summary>The dialogue presenter supplies the localized text and closes this handle on dismissal.</summary>
	public DialogueLine? BeginDialogue(string text)
	{
		if (!IsInsideTree() || _playback == null || string.IsNullOrWhiteSpace(text)) return null;
		if (PlayClip("speak", _playback.Current.Orientation, AnimationPriority.Action, ClipFallback.Refuse)
			!= ClipRequestResult.Played) return null;
		return CurrentLine = new DialogueLine(text);
	}

	public void EndDialogue(DialogueLine line)
	{
		if (CurrentLine != null && ReferenceEquals(CurrentLine, line)) CancelPlayback();
	}

	/// <summary>Requests a clip for this actor. A refused request leaves its state untouched.</summary>
	public ClipRequestResult PlayClip(string id, Orientation orientation, AnimationPriority priority, ClipFallback fallback)
	{
		if (_playback == null)
			return ClipRequestResult.Unavailable;

		var previous = _playback.Current;
		var result = _playback.Request(id, orientation, priority, fallback);
		if (result == ClipRequestResult.Unavailable || result == ClipRequestResult.SafeIdle)
			GD.PushWarning($"{GetPath()}: clip {id}/{orientation} unavailable ({result}).");
		if (result is ClipRequestResult.Played or ClipRequestResult.SafeIdle)
		{
			if (_playback.Priority != AnimationPriority.Walk || _playback.Current.Id != "walk")
				StopMovement();
			ApplyClip(previous);
		}
		return result;
	}

	public void CancelPlayback()
	{
		StopMovement();
		if (_playback == null)
			return;

		var previous = _playback.Current;
		_playback.Cancel();
		ApplyClip(previous);
	}

	private void StopMovement()
	{
		if (_movement is { IsMoving: true })
			_movement = new MoveCharacter(_movement.Position, _walkSpeed);
		SetProcess(false);
	}

	private bool IsAvailable(ClipDefinition clip)
	{
		if (_player == null || !_player.HasAnimation(clip.ResourceName))
			return false;
		var animation = _player.GetAnimation(clip.ResourceName);
		return Mathf.IsEqualApprox((float)animation.Length, clip.Duration)
			&& (animation.LoopMode != Animation.LoopModeEnum.None) == clip.Loop;
	}

	private void ApplyClip(ClipDefinition? previous)
	{
		if (_playback == null || Rig == null || _player == null)
			return;

		var clip = _playback.Current;
		if (clip.Id != "speak") CurrentLine = null;
		Rig.Scale = new Vector2(clip.Mirror ? -1 : 1, 1);
		if (ClipPlayback.RequiresRestart(previous, clip) || _player.CurrentAnimation != clip.ResourceName)
		{
			// Expression changes must release mouth/reaction parameters immediately.
			var expression = previous?.Id is "speak" or "fear" or "surprise"
				|| clip.Id is "speak" or "fear" or "surprise";
			_player.Play(clip.ResourceName, expression ? 0.0 : -1.0);
			if (expression) _player.Advance(0);
			if (clip.Id == "walk")
				_player.Seek(0.175, true);
		}
	}

	private void OnAnimationFinished(StringName resourceName)
	{
		if (_playback == null)
			return;
		var previous = _playback.Current;
		if (_playback.Complete(resourceName.ToString()))
			ApplyClip(previous);
	}

	private void ConnectPlayer()
	{
		if (_player != null && !_subscribed)
		{
			_player.AnimationFinished += OnAnimationFinished;
			_subscribed = true;
		}
	}

	private void DisconnectPlayer()
	{
		if (_player != null && _subscribed)
			_player.AnimationFinished -= OnAnimationFinished;
		_subscribed = false;
	}

	public override void _Notification(int what)
	{
		if (what == NotificationPostEnterTree && _playback != null)
		{
			ConnectPlayer();
			ApplyClip(null);
		}
	}

	public override void _ExitTree()
	{
		CurrentLine = null;
		DisconnectPlayer();
		StopMovement();
		_playback?.Cancel();
		_player?.Stop();
	}

	private void PlaceAtFeet()
	{
		if (_movement == null)
			return;

		Position = new Vector2(_projection.ProjectX(_movement.Position), _projection.ProjectY(_groundY));
	}
}
