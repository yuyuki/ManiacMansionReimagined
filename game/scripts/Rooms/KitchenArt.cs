using Godot;

namespace ManiacMansionReimagined.Rooms;

internal static class KitchenArt
{
    internal static readonly Texture2D Sheet = GD.Load<Texture2D>("res://assets/ui/kitchen.svg");

    internal static Rect2 Region(string item)
    {
        int tile = item switch
        {
            "batteries" => 0, "envelope" => 1, "jar" => 2, "waterJar" => 3, "cheese" => 4,
            "lettuce" => 5, "bottles" => 6, "pepsi" => 7, "flashlight" => 8, "chainsaw" => 9,
            _ => throw new System.ArgumentException(item)
        };
        return new Rect2(tile % 5 * 128, tile / 5 * 128, 128, 128);
    }

    internal static AtlasTexture Icon(string item) => new() { Atlas = Sheet, Region = Region(item) };
}
