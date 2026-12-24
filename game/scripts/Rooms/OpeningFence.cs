using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Foreground in the 1820 × 1024 room viewport. The gap on the right leads to the lawn.</summary>
internal partial class OpeningFence : Node2D
{
    internal static readonly Rect2 Sign = new(152, 493, 196, 146);
    internal static readonly Rect2 Gate = new(1380, 568, 300, 410);
    internal static readonly Vector2 FenceFeet = new(Gate.GetCenter().X, 815);
    internal static readonly Vector2 YardFeet = new(1590, 866);

    public override void _Draw()
    {
        var ink = new Color("070a21");
        var steel = new Color("43466b");
        var rim = new Color("a4a8cc");
        foreach (var (left, right) in new[] { (0, 1380), (1680, 1820) })
        {
            foreach (int y in new[] { 470, 704 })
            {
                DrawRect(new Rect2(left, y, right - left, 24), ink);
                DrawRect(new Rect2(left, y + 3, right - left, 5), steel);
            }
            for (int x = left + 24; x < right; x += 68)
            {
                DrawRect(new Rect2(x - 9, 414, 18, 376), ink);
                DrawRect(new Rect2(x - 6, 419, 4, 366), steel);
                DrawColoredPolygon([new(x, 355), new(x + 21, 405), new(x, 433), new(x - 21, 405)], ink);
                DrawColoredPolygon([new(x, 364), new(x - 15, 404), new(x, 420)], steel);
                DrawLine(new(x, 363), new(x - 16, 404), rim, 3, true);
                DrawCircle(new(x, 445), 14, ink);
                DrawArc(new(x, 445), 11, 3.4f, 4.9f, 9, rim, 3, true);
            }
        }
        foreach (int x in new[] { 1380, 1680 })
        {
            DrawRect(new Rect2(x - 31, 365, 62, 440), ink);
            DrawRect(new Rect2(x - 26, 370, 16, 428), steel);
            DrawCircle(new(x, 346), 43, ink);
            DrawCircle(new(x, 346), 33, new Color("ffaf46"));
            DrawCircle(new(x - 8, 336), 20, new Color("fff5be"));
        }
        DrawRect(Sign.Grow(7), ink);
        DrawRect(Sign, new Color("ffcd64"));
        DrawRect(Sign.Grow(-7), new Color("85252a"), false, 6);
        DrawColoredPolygon([new(250, 509), new(320, 620), new(180, 620)], new Color("922129"));
        DrawLine(new(250, 544), new(250, 585), Colors.White, 13);
        DrawCircle(new(250, 602), 7, Colors.White);
        foreach (int x in new[] { 174, 326 }) DrawCircle(new(x, 566), 5, ink);
    }
}
