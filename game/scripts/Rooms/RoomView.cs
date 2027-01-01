#nullable enable
using Godot;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

public partial class RoomView : TextureRect
{
	private CharacterView? _character;

	[Export] public float StartFraction { get; set; } = 0.18f;
	[Export] public float GroundFraction { get; set; } = 0.84f;
	[Export(PropertyHint.Range, "0.1,2,0.01")] public float ActorScale { get; set; } = 1;
	[Export(PropertyHint.Range, "0.5,2,0.05")] public float WalkRate { get; set; } = 1;
	[Export(PropertyHint.Range, "0,1,0.001")] public float WalkableFrom { get; set; }

	public bool IsGround(Vector2 point) => point.Y >= WalkableFrom * Size.Y
		&& Projection().TryMapClick(point.X, point.Y, out _, out _);

	public RoomCoordinateMapper Projection()
	{
		var room = Texture.GetSize();
		if (StretchMode == StretchModeEnum.KeepAspectCovered)
		{
			float scale = Mathf.Max(Size.X / room.X, Size.Y / room.Y);
			var offset = (Size - room * scale) / 2;
			return new(offset.X, offset.Y, scale, room.X, room.Y);
		}
		return RoomCoordinateMapper.Fit(Size.X, Size.Y, room.X, room.Y);
	}

	public void Bind(CharacterView character)
	{
		if (Texture == null || Texture.GetWidth() <= 0 || Texture.GetHeight() <= 0)
		{
			GD.PushError($"{GetPath()} requires a room texture.");
			return;
		}

		if (!character.Initialize(Texture.GetWidth() * StartFraction, Texture.GetHeight() * GroundFraction,
			actorScale: ActorScale, walkRate: WalkRate))
			return;

		_character = character;
		UpdateProjection();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized)
			UpdateProjection();
	}

	private void UpdateProjection()
	{
		if (_character == null || Texture == null)
			return;

		_character.SetProjection(Projection());
	}

	public override void _GuiInput(InputEvent input)
	{
		if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
			&& _character?.TryMoveTo(click.Position) == true)
			AcceptEvent();
	}
}
