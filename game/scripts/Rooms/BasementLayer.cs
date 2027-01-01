using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class BasementLayer : Node2D
{
    private PrisonState _state = null!;
    internal static readonly Vector2 StairLanding = new(1410, 650);
    // Leave room for the leading foot between the pivot and the left jamb (x = 18).
    internal static readonly Vector2 PrisonThreshold = new(125, 608);
    internal static readonly Vector2 PrisonLanding = new(170, 650);
    private static readonly Vector2 Keyhole = new(44, 386);

    internal static YardDetails? Hit(Vector2 point, PrisonState state)
    {
        if (new Rect2(0, 105, 115, 500).HasPoint(point))
            return new("entryDoor", Keyhole, PrisonLanding);
        if (new Rect2(1325, 145, 190, 415).HasPoint(point))
            return new("stairs", new(1420, 410), StairLanding);
        if (new Rect2(100, 295, 130, 120).HasPoint(point))
            return new("fuseBox", new(160, 355), new(250, 780));
        return null;
    }

    private float _phase;

    public override void _Process(double delta)
    {
        if (_state == null) return;
        float end = _state.EntryOpen ? 1 : 0;
        _phase = Mathf.MoveToward(_phase, end, (float)delta / .62f);
        QueueRedraw();
        SetProcess(_phase != end);
    }

    internal void Refresh(PrisonState state)
    {
        _state = state;
        SetProcess(true);
        QueueRedraw();
    }

    public override void _Draw()
    {
        var wall = GetParent<RoomView>().Texture;
        var size = wall.GetSize();
        // Keep the painted, riveted frame in place. Only the inset panel swings.
        Vector2[] frame = [new(2, 110), new(112, 132), new(112, 540), new(2, 607)];
        Vector2[] frameUv = [new Vector2(17, 193) / size, new Vector2(99, 208) / size,
            new Vector2(99, 537) / size, new Vector2(17, 572) / size];
        DrawColoredPolygon(frame, Colors.White, frameUv, wall);
        Vector2[] opening = [new(18, 137), new(100, 151), new(100, 523), new(18, 575)];
        DrawColoredPolygon(opening, new Color("090820"));
        // Hide the painted handle tip on the jamb even when the panel is open.
        DrawTextureRectRegion(wall, new(99, 326, 10, 29), new(89, 333, 7, 24));
        var angle = Mathf.SmoothStep(0, 1, _phase) * Mathf.Pi * .5f;
        float swing = Mathf.Sin(angle);
        float x = 100 - 82 * Mathf.Cos(angle);
        if (x >= 99) return;
        Vector2[] panel = [new(x, 137 + 44 * swing), opening[1], opening[2], new(x, 575 - 85 * swing)];
        var tint = Colors.White.Lerp(new Color("596292"), swing);
        float heightScale = 1.3f - .14f * swing;
        var panelUv = new Vector2[4];
        for (int i = 0; i < panel.Length; i++)
        {
            float u = Mathf.InverseLerp(x, 100, panel[i].X);
            float v = (panel[i].Y - 352 + 12 * u) / heightScale;
            panelUv[i] = new Vector2(30 + 60 * u, 375 + v) / size;
        }
        DrawColoredPolygon(panel, tint, panelUv, wall);

        // Shift the original keyhole 13 texture pixels left under the handle pivot.
        // Include enough adjacent steel to cover its former position.
        Vector2[] patch = [new(53, 394), new(87, 394), new(87, 427), new(53, 427)];
        var patchUv = new Vector2[4];
        for (int i = 0; i < patch.Length; i++)
        {
            patchUv[i] = patch[i] / size;
            float u = (patch[i].X - 13 - 30) / 60;
            patch[i] = new(Mathf.Lerp(x, 100, u), 352 - 12 * u + (patch[i].Y - 375) * heightScale);
        }
        DrawColoredPolygon(patch, tint, patchUv, wall);
        DrawLine(panel[0], panel[3], new Color("353c56"), 3, true);
    }
}
