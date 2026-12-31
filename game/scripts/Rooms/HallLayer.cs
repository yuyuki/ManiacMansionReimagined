#nullable enable
using Godot;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Room 10 uses the native 1536 × 1024 canvas for both picking and drawing.</summary>
internal partial class HallLayer : Node2D
{
    internal Texture2D Background = null!;
    private bool _front, _kitchen, _lounge, _basement;

    internal static readonly Vector2 BasementLanding = new(1192, 699);
    internal static readonly Vector2 LoungeLanding = new(1370, 735);

    private static readonly (string Id, Rect2 Bounds, Vector2 Feet)[] Objects =
    [
        ("gargoyle", new(588, 405, 137, 113), new(554, 696)),
        ("ornament", new(871, 405, 139, 113), new(1004, 696)),
        ("plant", new(519, 448, 120, 83), default),
        ("plant", new(987, 448, 128, 83), default),
        ("vase", new(541, 531, 90, 130), default),
        ("vase", new(1005, 531, 90, 130), default),
        ("front", new(9, 170, 192, 530), new(177, 731)),
        ("clock", new(240, 278, 117, 371), default),
        ("kitchen", new(412, 287, 139, 351), new(482, 699)),
        ("stain", new(633, 272, 78, 89), default),
        ("basement", new(1121, 287, 144, 351), BasementLanding),
        ("lounge", new(1425, 244, 97, 470), LoungeLanding),
        ("stairs", new(710, 153, 276, 504), new(803, 705))
    ];

    internal static readonly Vector2 LoungeThreshold = new(1460, 688);
    private float _swing, _loungeSwing;
    internal bool LoungeReady => _loungeSwing >= 1;
    private float _basementSwing;

    internal void SwingFromInside()
    {
        // The inside latch lets the actor out, but cannot hold the door for re-entry.
        _basementSwing = 1;
        QueueRedraw();
    }
    internal bool KitchenReady => _swing >= 1;

    public override void _Process(double delta)
    {
        float next = Mathf.MoveToward(_swing, _kitchen ? 1 : 0, (float)delta * 3);
        float basement = Mathf.MoveToward(_basementSwing, _basement ? 1 : 0, (float)delta * 1.8f);
        float lounge = Mathf.MoveToward(_loungeSwing, _lounge ? 1 : 0, (float)delta * 3);
        if (next == _swing && basement == _basementSwing && lounge == _loungeSwing) return;
        _loungeSwing = lounge;
        _basementSwing = basement;
        _swing = next;
        QueueRedraw();
    }

    internal static YardDetails? Hit(Vector2 point)
    {
        foreach (var (id, bounds, feet) in Objects)
            if (bounds.HasPoint(point)) return new(id, bounds.GetCenter(), feet);
        return null;
    }

    internal void Refresh(bool front, bool kitchen, bool lounge, bool basement)
    {
        (_front, _kitchen, _lounge, _basement) = (front, kitchen, lounge, basement);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_front)
        {
            Leaf(new(37, 298), new(110, 309), new(110, 665), new(37, 699));
            Leaf(new(180, 318), new(110, 309), new(110, 665), new(180, 636));
        }
        if (_swing > 0) Leaf(new(535, 305), new(431, 305), new(431, 633), new(535, 633), _swing);
        if (_loungeSwing > 0) Leaf(new(1499, 273), new(1439, 298), new(1439, 668), new(1499, 702), _loungeSwing);
        if (_basementSwing > 0)
            Leaf(new(1138, 305), new(1246, 305), new(1246, 633), new(1138, 633), _basementSwing);
        if (_basement)
            DrawLine(new(641, 522), new(700, 522), new Color("ffe28a"), 4, true);
    }

    // Keep the hinge fixed and project the original panel into the recess.
    private void Leaf(Vector2 top, Vector2 edge, Vector2 foot, Vector2 bottom, float progress = 1)
        => DrawLeaf(this, Background, top, edge, foot, bottom, progress);

    internal static void DrawLeaf(CanvasItem layer, Texture2D texture, Vector2 top, Vector2 edge,
        Vector2 foot, Vector2 bottom, float progress = 1)
    {
        Vector2[] panel = [top, edge, foot, bottom];
        layer.DrawColoredPolygon(panel, new Color("100f26"));
        for (int i = 0; i < panel.Length; i++) panel[i] /= texture.GetSize();
        float t = Mathf.SmoothStep(0, 1, progress);
        layer.DrawPolygon(new Vector2[] { top, top.Lerp(edge, 1 - .71f * t) + new Vector2(0, 22 * t),
            bottom.Lerp(foot, 1 - .71f * t) - new Vector2(0, 22 * t), bottom },
            new Color[] { new(.72f, .68f, .75f) }, panel, texture);
    }
}
