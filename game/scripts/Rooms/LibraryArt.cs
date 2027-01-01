using Godot;

namespace ManiacMansionReimagined.Rooms;

internal static class LibraryArt
{
    // Draw last on the room layer, below the party and the interface.
    internal static void Draw(CanvasItem canvas, bool leftOn, bool rightOn, bool lit, bool phoneRepaired)
    {
        DrawShade(canvas, 254, leftOn);
        DrawShade(canvas, 1387, rightOn);
        if (phoneRepaired)
        {
            canvas.DrawCircle(new(1284, 527), 4, new Color("07351e"), true, -1, true);
            canvas.DrawCircle(new(1284, 527), 2.5f, new Color("a4ff79"), true, -1, true);
        }

        DrawSwitch(canvas, new(255, 456), leftOn);
        DrawSwitch(canvas, new(1387, 450), rightOn);
        if (!lit)
        {
            foreach (int x in new[] { 102, 123 })
                canvas.DrawArc(new(x, 423), 7, Mathf.Pi, Mathf.Tau, 12, new Color("99aed3"), 2, true);
        }
    }

    private static void DrawShade(CanvasItem canvas, float x, bool on)
    {
        // Both bulbs are already bright in room_05. Mask each unlit shade separately.
        if (on) return;
        Vector2[] shade = [new(x - 28, 259), new(x - 19, 256), new(x + 19, 256),
            new(x + 28, 259), new(x + 10, 306), new(x - 10, 306)];
        canvas.DrawColoredPolygon(shade, new Color("25203bbd"));
        canvas.DrawColoredPolygon([new(x + 10, 258), new(x + 26, 260),
            new(x + 9, 305), new(x + 4, 305)], new Color("1c193960"));
        canvas.DrawLine(new(x - 19, 259), new(x + 15, 259), new Color("f5dae7b0"), 2, true);
    }

    private static void DrawSwitch(CanvasItem canvas, Vector2 center, bool on)
    {
        canvas.DrawCircle(center, 10, new Color("160f1b"), true, -1, true);
        canvas.DrawCircle(center, 8, new Color(on ? "ffa129" : "95a6cc"), true, -1, true);
        canvas.DrawCircle(center, 6, new Color(on ? "843b16" : "273352"), true, -1, true);
        canvas.DrawCircle(center + new Vector2(0, on ? -2 : 2), 3,
            new Color(on ? "fff6a0" : "cbdbff"), true, -1, true);
    }
}
