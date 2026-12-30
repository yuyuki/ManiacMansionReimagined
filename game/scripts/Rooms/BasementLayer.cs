using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class BasementLayer : Node2D
{
    private PrisonState _state = null!;
    internal static readonly Vector2 StairLanding = new(1410, 650);

    internal static YardDetails? Hit(Vector2 point, PrisonState state)
    {
        if (new Rect2(0, 170, 125, 430).HasPoint(point))
            return new("entryDoor", new(65, 390), new(170, 780));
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
        _phase = Mathf.MoveToward(_phase, end, (float)delta * 2.8f);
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
        if (_phase <= 0) return;
        Vector2[] edge = [new(20, 196), new(98, 210), new(98, 531), new(20, 564)];
        DrawColoredPolygon(edge, new Color("090820"));
        var image = GetParent<RoomView>().Texture;
        var uv = new Vector2[4];
        for (int i = 0; i < edge.Length; i++)
        {
            uv[i] = edge[i] / image.GetSize();
            edge[i].X = Mathf.Lerp(edge[i].X, 20, .87f * Mathf.Sin(_phase * Mathf.Pi / 2));
        }
        DrawColoredPolygon(edge, Colors.White, uv, image);
        DrawLine(edge[1], edge[2], new Color("848bb7"), 3, true);
    }
}
