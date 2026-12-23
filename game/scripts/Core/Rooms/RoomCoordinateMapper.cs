using System;

namespace ManiacMansionReimagined.Core.Rooms;

/// <summary>Centered, aspect-preserving projection between the room and its control.</summary>
public readonly record struct RoomCoordinateMapper(float Left, float Top, float Scale, float Width, float Height)
{
	public static RoomCoordinateMapper Fit(float viewWidth, float viewHeight, float roomWidth, float roomHeight)
	{
		if (viewWidth <= 0 || viewHeight <= 0 || roomWidth <= 0 || roomHeight <= 0)
			return default;

		var scale = Math.Min(viewWidth / roomWidth, viewHeight / roomHeight);
		return new RoomCoordinateMapper(
			(viewWidth - roomWidth * scale) / 2,
			(viewHeight - roomHeight * scale) / 2,
			scale, roomWidth, roomHeight);
	}

	public bool TryMapClick(float x, float y, out float roomX, out float roomY)
	{
		roomX = roomY = 0;
		if (!float.IsFinite(x) || !float.IsFinite(y) || Scale <= 0 ||
			x < Left || y < Top || x >= Left + Width * Scale || y >= Top + Height * Scale)
			return false;

		roomX = (x - Left) / Scale;
		roomY = (y - Top) / Scale;
		return true;
	}

	public float ProjectX(float roomX) => Left + roomX * Scale;
	public float ProjectY(float roomY) => Top + roomY * Scale;
}
