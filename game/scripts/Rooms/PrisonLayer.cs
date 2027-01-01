using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class PrisonLayer : Node2D
{
    private PrisonState _state = null!;
    internal static readonly Vector2 EntryThreshold = new(1310, 580);
    internal static readonly Vector2 EntryLanding = new(1310, 720);

    internal static YardDetails? Hit(Vector2 point, PrisonState state)
    {
        if (new Rect2(1190, 145, 245, 450).HasPoint(point))
            return new("entryDoor", new(1310, 420), new(1310, 650));
        if (state.OuterOpen && new Rect2(230, 210, 145, 305).HasPoint(point))
            return new("innerDoor", new(300, 430), new(500, 780));
        if (new Rect2(375, 268, 55, 66).HasPoint(point))
            return new("topLock", new(402, 302), new(500, 780));
        if (new Rect2(375, 476, 55, 66).HasPoint(point))
            return new("bottomLock", new(402, 510), new(500, 780));
        if (new Rect2(130, 145, 340, 450).HasPoint(point))
            return new("outerDoor", new(300, 430), new(500, 780));
        if (state.BadgeAvailable && new Rect2(634, 661, 80, 66).HasPoint(point))
            return new("badge", new(674, 692), new(748, 710));
        if (new Rect2(165, 490, 500, 205).HasPoint(point))
            return new("skeleton", new(390, 600), new(450, 780));
        if (new Rect2(525, 140, 150, 150).HasPoint(point))
            return new("leftWindow", new(600, 240), new(600, 780));
        if (new Rect2(1030, 140, 150, 150).HasPoint(point))
            return new("rightWindow", new(1105, 240), new(1105, 780));
        // Even the fastest kid needs more than the three-second window to reach the sill.
        if (new Rect2(658, 509, 89, 72).HasPoint(point))
            return new("brick", new(700, 548), new(623, 650));
        if (new Rect2(745, 140, 290, 230).HasPoint(point))
            return new("candleHolder", new(890, 315), new(890, 780));
        return null;
    }

    private readonly Texture2D _badge = KitchenArt.Icon("badge");
    private float _entry, _outer, _brick, _top, _bottom;

    internal void Refresh(PrisonState state)
    {
        _state = state;
        SetProcess(true);
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (_state == null) return;
        bool moving = false;
        void Approach(ref float phase, bool open, float speed)
        {
            float end = open ? 1 : 0;
            phase = Mathf.MoveToward(phase, end, (float)delta * speed);
            moving |= phase != end;
        }
        Approach(ref _brick, _state.BrickSeconds > 0, 5);
        Approach(ref _entry, _state.EntryOpen, 2.8f);
        Approach(ref _top, _state.TopLockOpen, 4);
        Approach(ref _bottom, _state.BottomLockOpen, 4);
        Approach(ref _outer, _state.OuterOpen, 2);
        QueueRedraw();
        SetProcess(moving);
    }

    public override void _Draw()
    {
        if (_state == null) return;
        var wall = GetParent<RoomView>().Texture;
        // The small red glint is baked into the floor. Restore adjacent stone after pickup.
        DrawTextureRectRegion(wall, new(655, 684, 40, 18), new(698, 684, 40, 18));
        if (_state.BadgeAvailable)
        {
            DrawSetTransform(new(674, 692), -.25f, new(1, .77f));
            DrawTextureRect(_badge, new(-29, -26, 64, 64), false, new Color("381122bb"));
            DrawTextureRect(_badge, new(-32, -32, 64, 64), false);
            DrawSetTransform(Vector2.Zero);
        }
        if (_brick > 0) DrawStone(wall);
        Door(wall, new(1241, 182, 143, 397), _entry, false);
        Door(wall, new(173, 183, 250, 393), _outer, true);
        if (_outer == 0)
        {
            Unlock(wall, new(386, 263), _top);
            Unlock(wall, new(386, 456), _bottom);
        }
    }

    private void DrawStone(Texture2D wall)
    {
        // Trace a stone in the bottom course and use its own painted face as texture.
        Vector2[] edge = [new(660, 546), new(678, 526), new(705, 521), new(726, 529),
            new(741, 554), new(729, 571), new(695, 576), new(667, 565)];
        var uv = new Vector2[edge.Length];
        for (int i = 0; i < edge.Length; i++) uv[i] = edge[i] / wall.GetSize();
        DrawColoredPolygon(edge, new Color("2a1019"));
        DrawSetTransform(new(5 * _brick, 10 * _brick));
        DrawPolyline([.. edge, edge[0]], new Color("401423", _brick), 6, true);
        DrawColoredPolygon(edge, Colors.White.Lerp(new Color("ffce91"), _brick), uv, wall);
        DrawPolyline([edge[0], edge[1], edge[2], edge[3]], new Color("ffc477", _brick), 3, true);
        DrawSetTransform(Vector2.Zero);
    }

    private void Door(Texture2D texture, Rect2 frame, float phase, bool inner)
    {
        if (phase <= 0) return;
        DrawRect(frame, new Color("090820"));
        if (inner)
        {
            DrawTextureRectRegion(texture, new(223, 208, 155, 344), new(1211, 154, 204, 431), new Color("9cb5ec"));
            DrawRect(new(264, 313, 66, 83), new Color("101127"));
            for (int i = 0; i < 12; i++)
                DrawCircle(new(278 + i % 3 * 18, 326 + i / 3 * 18), 5, new Color("56b8e4"));
        }
        else
        {
            for (int i = 0; i < 5; i++)
                DrawLine(new(1241, 495 + i * 19), new(1384, 495 + i * 19), new Color("28234c"), 5);
        }
        float width = frame.Size.X * Mathf.Lerp(1, .09f, Mathf.Sin(phase * Mathf.Pi / 2));
        DrawTextureRectRegion(texture, new(frame.Position, new(width, frame.Size.Y)), frame);
        DrawLine(frame.Position + Vector2.Right * width, new(frame.Position.X + width, frame.End.Y), new Color("7264aa"), 4);
    }

    private void Unlock(Texture2D texture, Vector2 origin, float phase)
    {
        if (phase <= 0) return;
        var body = new Rect2(origin + new Vector2(0, 34), new(38, 36));
        DrawRect(body, new Color("261c50"));
        DrawTextureRectRegion(texture, new(body.Position + new Vector2(9, 14) * phase, body.Size), body);
    }
}
