using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Road coordinates in the 1820 × 1024 covered view of room 44.</summary>
internal partial class OpeningFence : Node2D
{
    internal static readonly Rect2 Sign = new(64, 486, 204, 129);
    internal string[] Inscription { get; init; } = [];
    internal static bool IsExit(Vector2 point) =>
        new Rect2(0, 638, 360, 215).HasPoint(point) || new Rect2(0, 853, 145, 171).HasPoint(point);
    internal static readonly Vector2 FenceFeet = new(125, 915);
    internal static readonly Vector2 YardFeet = new(1590, 866);

    public override void _Draw()
    {
        var font = GD.Load<Font>("res://assets/fonts/Bungee-Regular.ttf");
        var ink = new Color("25151c");
        DrawRect(Sign.Grow(-7), new Color("ffcd64"));
        DrawColoredPolygon([new(91, 500), new(103, 523), new(79, 523)], new Color("a63024"));
        DrawLine(new(91, 507), new(91, 515), Colors.White, 3);
        DrawCircle(new(91, 519), 1.5f, Colors.White);
        for (int i = 0; i < Inscription.Length; i++)
        {
            int size = i == 0 ? 22 : 17;
            int left = i == 0 ? 42 : 12;
            float width = Sign.Size.X - left - 12;
            while (size > 10 && font.GetStringSize(Inscription[i], fontSize: size).X > width) size--;
            DrawString(font, Sign.Position + new Vector2(left, 36 + i * 24),
                Inscription[i], HorizontalAlignment.Center, width, size, ink);
        }
    }
}
