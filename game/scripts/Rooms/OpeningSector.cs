using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Two curved choices with a transparent hub. The hit test follows the painted sector.</summary>
internal partial class OpeningSector : BaseButton
{
    internal bool Inventory { get; init; }
    private Vector2[] _outline = [];
    private static readonly Color Ink = new("0c0b21");

    public override void _Ready()
    {
        Size = new Vector2(440, 440);
        MouseDefaultCursorShape = CursorShape.PointingHand;
        FocusMode = FocusModeEnum.None;
        var points = new Vector2[99];
        for (int i = 0; i <= 48; i++)
        {
            float angle = (Inventory ? Mathf.Pi : 0) + Mathf.Lerp(-1.445f, 1.445f, i / 48f);
            var ray = Vector2.Right.Rotated(angle);
            points[i] = Size / 2 + ray * 214;
            points[97 - i] = Size / 2 + ray * 48;
        }
        points[98] = points[0];
        _outline = points;
        MouseEntered += QueueRedraw;
        MouseExited += QueueRedraw;
    }

    public override bool _HasPoint(Vector2 point) =>
        _outline.Length > 0 && Geometry2D.IsPointInPolygon(point, _outline);

    public override void _Draw()
    {
        var fill = new Color(Inventory ? "633899" : "128157");
        DrawColoredPolygon(_outline[..^1], IsHovered() ? fill.Lightened(0.25f) : fill);
        DrawPolyline(_outline, Ink, 14, true);
        DrawPolyline(_outline, fill.Lightened(0.65f), 5, true);
        var p = new Vector2(Inventory ? 89 : 351, 189);
        if (Inventory)
        {
            DrawRect(new Rect2(p + new Vector2(-14, -40), 28, 22), Ink, false, 8);
            DrawRect(new Rect2(p + new Vector2(-41, -29), 82, 65), Ink);
            DrawRect(new Rect2(p + new Vector2(-35, -23), 70, 53), new Color("c37226"));
            DrawRect(new Rect2(p + new Vector2(-35, -23), 70, 27), new Color("ffac36"));
            DrawRect(new Rect2(p + new Vector2(-8, -4), 16, 18), Ink);
            DrawRect(new Rect2(p + new Vector2(-4, 0), 8, 10), new Color("ffe67b"));
        }
        else
        {
            DrawLine(p + new Vector2(-16, 14), p + new Vector2(-42, 40), Ink, 22, true);
            DrawLine(p + new Vector2(-16, 14), p + new Vector2(-42, 40), new Color("ffad3d"), 11, true);
            DrawCircle(p + new Vector2(7, -7), 36, Ink);
            DrawCircle(p + new Vector2(7, -7), 28, new Color("90e6ff"));
            DrawArc(p + new Vector2(7, -7), 20, 3.4f, 4.9f, 12, Colors.White, 6, true);
        }
    }
}
