using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>One clickable slice of the contextual wheel, with a transparent hub.</summary>
internal partial class OpeningSector : BaseButton
{
    internal static readonly Vector2 WheelSize = new(144, 144);
    private static readonly Texture2D Icons = GD.Load<Texture2D>("res://assets/ui/actions.svg");
    private static readonly Color Ivory = new("fff1d2");
    private static readonly Color Gold = new("ffb849");
    private readonly Vector2[] _outline = new Vector2[66];
    private readonly string _verb;
    private readonly Vector2 _iconCenter;

    public OpeningSector(string verb, int index, int count)
    {
        _verb = verb;
        Name = char.ToUpperInvariant(verb[0]) + verb[1..];
        Size = WheelSize;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        FocusMode = FocusModeEnum.None;

        float angle = Mathf.Pi + index * Mathf.Tau / count;
        float halfWidth = Mathf.Pi / count - 0.035f;
        _iconCenter = Size / 2 + Vector2.Right.Rotated(angle) * 47;
        for (int i = 0; i <= 32; i++)
        {
            var ray = Vector2.Right.Rotated(angle + Mathf.Lerp(-halfWidth, halfWidth, i / 32f));
            _outline[i] = Size / 2 + ray * 71;
            _outline[65 - i] = Size / 2 + ray * 22;
        }
        MouseEntered += QueueRedraw;
        MouseExited += QueueRedraw;
    }

    public override bool _HasPoint(Vector2 point) => Geometry2D.IsPointInPolygon(point, _outline);

    public override void _Draw()
    {
        var fill = new Color(_verb == "inventory" ? "502e78eb" : "16203aeb");
        DrawColoredPolygon(_outline, IsHovered() ? fill.Lightened(0.24f) : fill);
        DrawSetTransform(_iconCenter);
        DrawIcon();
    }

    private void DrawIcon()
    {
        if (_verb == "take")
        {
            DrawColoredPolygon([new(2, -15), new(9, -9), new(2, -3), new(-5, -9)], Gold);
            DrawColoredPolygon([new(-9, 2), new(-5, -1), new(3, -1), new(5, 1),
                new(3, 3), new(-2, 3), new(-2, 5), new(4, 5), new(12, -2),
                new(14, -2), new(16, 0), new(6, 10), new(-9, 10)], Ivory);
            DrawRect(new Rect2(-15, 0, 4, 12), Gold);
            return;
        }

        // Rows of four 64 px tiles in actions.svg.
        var (column, row) = _verb switch
        {
            "inventory" => (0, 0),
            "inspect" => (1, 0),
            "read" => (2, 0),
            "tap" => (3, 0),
            "open" => (0, 1),
            "close" => (1, 1),
            "unlock" => (2, 1),
            "depositKey" => (3, 1),
            "lift" => (0, 2),
            "raise" => (1, 2),
            "lower" => (2, 2),
            "part" => (3, 2),
            "send" => (0, 3),
            "detach" => (1, 3),
            "turn" => (2, 3),
            "ring" => (3, 3),
            _ => throw new System.ArgumentException($"Unknown wheel action '{_verb}'.")
        };
        DrawTextureRectRegion(Icons, new Rect2(-16, -16, 32, 32), new Rect2(column * 64, row * 64, 64, 64));
    }
}
