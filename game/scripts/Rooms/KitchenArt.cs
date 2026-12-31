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

    private static readonly Texture2D Extras = GD.Load<Texture2D>("res://assets/ui/kitchen_extras.svg");

    internal static readonly Texture2D Tape = GD.Load<Texture2D>("res://assets/ui/cassette.png");
    private static readonly Texture2D Props = GD.Load<Texture2D>("res://assets/ui/room_props.svg");

    internal static Texture2D Icon(string item)
    {
        if (item == "cassette") return Tape;
        int prop = item switch { "badge" => 0, "rusty_key" => 2, "glowing_key" => 3, _ => -1 };
        if (prop >= 0) return new AtlasTexture { Atlas = Props, Region = new Rect2(prop * 128, 0, 128, 128) };
        int index = item switch { "hamster" => 0, "remains" => 1, "quarter" => 2, _ => -1 };
        return index < 0 ? new AtlasTexture { Atlas = Sheet, Region = Region(item) }
            : new AtlasTexture { Atlas = Extras, Region = new Rect2(index * 128, 0, 128, 128) };
    }
}
