#nullable enable
using Godot;
using ManiacMansionReimagined.Characters;
using ManiacMansionReimagined.Rooms;

namespace ManiacMansionReimagined;

public partial class Main : Control
{
	public override void _Ready()
	{
		var room = GetNodeOrNull<RoomView>("RoomView");
		var character = GetNodeOrNull<CharacterView>("Bernard");
		if (room == null || character == null)
		{
			GD.PushError("Main requires a RoomView and a CharacterView named Bernard.");
			return;
		}

		room.Bind(character);
	}
}
