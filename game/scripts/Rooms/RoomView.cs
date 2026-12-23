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

	public void Bind(CharacterView character)
	{
		if (Texture == null || Texture.GetWidth() <= 0 || Texture.GetHeight() <= 0)
		{
			GD.PushError($"{GetPath()} requires a room texture.");
			return;
		}

		if (!character.Initialize(Texture.GetWidth() * StartFraction, Texture.GetHeight() * GroundFraction))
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

		var room = Texture.GetSize();
		var projection = RoomCoordinateMapper.Fit(Size.X, Size.Y, room.X, room.Y);
		_character.SetProjection(projection);
	}

	public override void _GuiInput(InputEvent input)
	{
		if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click
			&& _character?.TryMoveTo(click.Position) == true)
			AcceptEvent();
	}
}
