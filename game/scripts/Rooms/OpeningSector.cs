#nullable enable
using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>One clickable slice of the contextual wheel, with a transparent hub.</summary>
internal partial class OpeningSector : BaseButton
{
    internal static readonly Vector2 WheelSize = new(216, 216);
    private static readonly Texture2D Icons = GD.Load<Texture2D>("res://assets/ui/actions.svg");
    private static readonly Texture2D Repair = GD.Load<Texture2D>("res://assets/ui/repair.svg");
    private static readonly Color Ivory = new("fff1d2");
    private static readonly Color Gold = new("ffb849");
    private readonly Vector2[] _outline = new Vector2[66];
    private readonly string _verb;
    private readonly Texture2D? _portrait;
    private readonly Vector2 _iconCenter;

    public OpeningSector(string verb, int index, int count, Texture2D? portrait)
    {
        _verb = verb;
        _portrait = portrait;
        Name = char.ToUpperInvariant(verb[0]) + verb[1..];
        Size = WheelSize;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        FocusMode = FocusModeEnum.None;

        float angle = Mathf.Pi + index * Mathf.Tau / count;
        float halfWidth = Mathf.Pi / count - 0.035f;
        _iconCenter = Size / 2 + Vector2.Right.Rotated(angle) * 70;
        for (int i = 0; i <= 32; i++)
        {
            var ray = Vector2.Right.Rotated(angle + Mathf.Lerp(-halfWidth, halfWidth, i / 32f));
            _outline[i] = Size / 2 + ray * 107;
            _outline[65 - i] = Size / 2 + ray * 32;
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
        if (_portrait != null)
        {
            var size = _portrait.GetSize();
            size *= 66 / Mathf.Max(size.X, size.Y);
            DrawTextureRect(_portrait, new Rect2(-size / 2, size), false);
            return;
        }
        if (_verb == "options")
        {
            for (int i = 0; i < 8; i++)
            {
                DrawSetTransform(_iconCenter, i * Mathf.Tau / 8);
                DrawRect(new Rect2(-3, -19, 6, 8), Ivory);
            }
            DrawCircle(Vector2.Zero, 14, Ivory);
            DrawCircle(Vector2.Zero, 7, new Color("16203a"));
            return;
        }
        if (_verb is "switch" or "give")
        {
            foreach (int side in new[] { -1, 1 })
            {
                var color = side < 0 ? Ivory : Gold;
                DrawCircle(new(side * 9, -7), 7, color);
                DrawArc(new(side * 9, 14), 7, Mathf.Pi, Mathf.Tau, 16, color, 5);
            }
            return;
        }
        if (_verb == "chest")
        {
            DrawRect(new(-16, -11, 32, 24), Gold);
            DrawLine(new(-16, -3), new(16, -3), new Color("472546"), 3);
            DrawRect(new(-4, -5, 8, 10), Ivory);
            return;
        }
        if (_verb == "teleport")
        {
            DrawColoredPolygon([new(-11, -4), new(11, -4), new(0, 15)], Gold);
            DrawCircle(new(0, -5), 11, Gold);
            DrawCircle(new(0, -5), 5, new Color("16203a"));
            DrawArc(new(0, 12), 15, 0, Mathf.Pi, 20, Ivory, 2, true);
            return;
        }
        if (_verb == "talk")
        {
            DrawRect(new Rect2(-15, -12, 30, 21), Ivory);
            DrawColoredPolygon([new(-9, 8), new(-9, 15), new(-2, 8)], Ivory);
            for (int i = -1; i <= 1; i++) DrawCircle(new(i * 8, -2), 2, Colors.Black);
            return;
        }
        if (_verb is "turnOn" or "turnOff")
        {
            DrawArc(Vector2.Zero, 13, -.28f * Mathf.Pi, 1.28f * Mathf.Pi, 36, Ivory, 3, true);
            DrawLine(new(0, -17), new(0, 1), Gold, 4, true);
            if (_verb == "turnOff") DrawLine(new(-14, 15), new(14, -13), Gold, 3, true);
            return;
        }
        if (_verb == "repair")
        {
            DrawTextureRect(Repair, new Rect2(-16, -16, 32, 32), false);
            return;
        }
        if (_verb is "use" or "insert")
        {
            DrawLine(new(-12, 12), new(7, -7), Ivory, 7, true);
            DrawCircle(new(-11, 11), 5, Ivory);
            DrawCircle(new(-11, 11), 2, Gold);
            DrawArc(new(7, -7), 7, 0, 1.5f * Mathf.Pi, 22, Gold, 5, true);
            return;
        }
        if (_verb == "take")
        {
            DrawColoredPolygon([new(2, -15), new(9, -9), new(2, -3), new(-5, -9)], Gold);
            DrawColoredPolygon([new(-9, 2), new(-5, -1), new(3, -1), new(5, 1),
                new(3, 3), new(-2, 3), new(-2, 5), new(4, 5), new(12, -2),
                new(14, -2), new(16, 0), new(6, 10), new(-9, 10)], Ivory);
            DrawRect(new Rect2(-15, 0, 4, 12), Gold);
            return;
        }

        if (_verb is "enter" or "leave" or "push" or "pull")
        {
            int side = _verb is "enter" or "push" ? 1 : -1;
            if (_verb is "enter" or "leave")
                DrawRect(new Rect2(-10, -14, 20, 28), Ivory, false, 2);
            else DrawLine(new(14, -12), new(14, 12), Ivory, 3);
            DrawLine(new(-12 * side, 0), new(9 * side, 0), Gold, 4);
            DrawColoredPolygon([new(12 * side, 0), new(2 * side, -8), new(2 * side, 8)], Gold);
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

            "raise" or "climb" => (1, 2),
            "lower" => (2, 2),
            "part" or "release" => (3, 2),
            "send" => (0, 3),
            "detach" => (1, 3),
            "turn" => (2, 3),
            "ring" => (3, 3),
            _ => throw new System.ArgumentException($"Unknown wheel action '{_verb}'.")
        };
        DrawTextureRectRegion(Icons, new Rect2(-16, -16, 32, 32), new Rect2(column * 64, row * 64, 64, 64));
    }
}
