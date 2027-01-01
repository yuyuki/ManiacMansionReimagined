using Godot;

namespace ManiacMansionReimagined.Rooms;

internal static class LoungeArt
{
    private static readonly Texture2D Sheet = GD.Load<Texture2D>("res://assets/ui/lounge_items.svg");
    private static readonly AtlasTexture Tube = new() { Atlas = Sheet, Region = new Rect2(0, 0, 128, 128) };
    private static readonly AtlasTexture Tools = new() { Atlas = Sheet, Region = new Rect2(128, 0, 128, 128) };

    internal static Texture2D Icon(string item) => item switch
    {
        "tube" => Tube,
        "tools" => Tools,
        _ => throw new System.ArgumentException(nameof(item))
    };

    internal static void DrawRadio(CanvasItem canvas, bool open, bool on, bool tubeInstalled)
    {
        // The closed, unpowered cabinet is painted into room_03.
        if (on)
        {
            canvas.DrawCircle(new(259, 468), 9, new Color("ff9f394a"), true, -1, true);
            canvas.DrawCircle(new(259, 468), 4, new Color("ffde54"), true, -1, true);
            canvas.DrawCircle(new(258, 467), 2, new Color("fffde0"), true, -1, true);
        }
        if (!open) return;

        // Recess inside the arched speaker grille. Keep both knobs and the drawer clear.
        Vector2[] rim = [new(227, 459), new(227, 435), new(231, 422), new(239, 411),
            new(251, 405), new(265, 405), new(278, 411), new(286, 422), new(290, 435),
            new(290, 459), new(227, 459)];
        canvas.DrawColoredPolygon(rim[..^1], new Color("28172a"));
        canvas.DrawPolyline(rim, new Color("48190d"), 4, true);
        canvas.DrawPolyline([new(230, 456), new(287, 456), new(287, 436)], new Color("cf7534"), 2, true);
        canvas.DrawLine(new(236, 451), new(281, 451), new Color("795449"), 5);
        canvas.DrawRect(new(246, 446, 26, 9), new Color("100c19"));
        for (int i = 0; i < 3; i++)
            canvas.DrawCircle(new(251 + 8 * i, 450), 2, new Color("dd9451"), true, -1, true);
        if (tubeInstalled)
            canvas.DrawTextureRect(Tube, new(237, 410, 44, 44), false);

        // The grille swings to the left, its edge resting just above the cabinet.
        Vector2[] grille = [new(226, 422), new(216, 412), new(205, 411), new(199, 422),
            new(199, 464), new(226, 459), new(226, 422)];
        canvas.DrawColoredPolygon(grille[..^1], new Color("863414"));
        canvas.DrawPolyline(grille, new Color("2e1009"), 3, true);
        canvas.DrawPolyline([new(202, 461), new(202, 423), new(206, 414), new(215, 415)],
            new Color("ffb143"), 2, true);
        for (int i = 0; i < 3; i++)
            canvas.DrawLine(new(207 + i * 6, 425 + i), new(207 + i * 6, 452 - i), new Color("391416"), 3);
    }
}
