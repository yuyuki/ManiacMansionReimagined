using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class LoungeLayer : Node2D
{
    private LoungeState _state = null!;
    internal static readonly Vector2 HallLanding = new(130, 780);

    internal static YardDetails? Hit(Vector2 point, LoungeState state)
    {
        if (new Rect2(0, 170, 125, 480).HasPoint(point))
            return new("loungeDoor", new(65, 430), HallLanding);
        if (state.TapeAvailable && new Rect2(235, 610, 90, 60).HasPoint(point))
            return new("cassette", new(280, 640), new(355, 670));
        if (new Rect2(185, 450, 160, 160).HasPoint(point))
            return new("cassettePlayer", new(260, 530), new(335, 780));
        if (!state.LeftWindowBroken && new Rect2(340, 190, 225, 330).HasPoint(point))
            return new("leftWindow", new(450, 370), new(460, 780));
        if (!state.RightWindowBroken && new Rect2(920, 190, 230, 330).HasPoint(point))
            return new("rightWindow", new(1035, 370), new(1030, 780));
        if (!state.ChandelierBroken && new Rect2(635, 88, 265, 250).HasPoint(point))
            return new("chandelier", new(765, 270), new(765, 780));
        if (state.ChandelierBroken && !state.KeyTaken && new Rect2(700, 590, 110, 75).HasPoint(point))
            return new("rustyKey", new(755, 625), new(830, 667));
        if (new Rect2(530, 390, 430, 250).HasPoint(point))
            return new("couch", new(750, 520), new(760, 785));
        if (new Rect2(1120, 230, 250, 140).HasPoint(point))
            return new("painting", new(1245, 310), new(1250, 780));
        return null;
    }

    private float _fall, _left, _right;

    public override void _Process(double delta)
    {
        if (_state == null) return;
        float dt = (float)delta;
        if (_state.LeftWindowBroken) _left = Mathf.Min(1, _left + dt * 2);
        if (_state.RightWindowBroken) _right = Mathf.Min(1, _right + dt * 2);
        if (_state.ChandelierBroken) _fall = Mathf.Min(1, _fall + dt * 1.65f);
        QueueRedraw();
        SetProcess(_state.PlayingCall || (_state.LeftWindowBroken && _left < 1) || (_state.RightWindowBroken && _right < 1)
            || (_state.ChandelierBroken && _fall < 1));
    }

    internal void Refresh(LoungeState state)
    {
        _state = state;
        SetProcess(true);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_state == null) return;
        if (_state.TapeAvailable) DrawCassette(new(280, 641));
        if (_state.TapeInserted)
        {
            DrawRect(new Rect2(208, 529, 104, 35), new Color("261833"));
            DrawRect(new Rect2(214, 535, 92, 23), new Color("655070"));
            DrawCircle(new(293, 546), 5, new Color(_state.PlayerOn ? "32f8aa" : "e1a34b"));
            for (int i = 0; i < 2; i++)
            {
                var reel = new Vector2(231 + i * 36, 546);
                DrawCircle(reel, 10, new Color("171b2b"));
                var radial = Vector2.Right.Rotated((float)_state.PlaybackSeconds * 6) * 7;
                DrawLine(reel - radial, reel + radial, Colors.White, 2, true);
            }
        }
        if (_state.LeftWindowBroken) DrawBrokenWindow(new(454, 335), _left);
        if (_state.RightWindowBroken) DrawBrokenWindow(new(1036, 335), _right);
        if (_state.ChandelierBroken)
        {
            // Continue the wallpaper stripes from the clear strip above the sofa.
            var wall = GetParent<RoomView>().Texture;
            DrawTextureRectRegion(wall, new(645, 124, 208, 202), new(645, 333, 208, 53));
            DrawLine(new(748, 120), new(748, 155), new Color("552221"), 5);
            DrawArc(new(748, 155), 7, 0, 5, 14, new Color("e6ad58"), 3, true);
            for (int i = 0; i < 16; i++)
            {
                float t = Mathf.Min(1, _fall * (1 + i % 4 * .08f));
                var p = new Vector2(748 + (i % 2 == 0 ? 1 : -1) * (32 + i * 9) * (.4f + .6f * t),
                    Mathf.Lerp(215 + i % 5 * 18, 633 + i % 5 * 11, t * t));
                DrawSetTransform(p, i + 6 * t);
                DrawColoredPolygon([new(0, -11), new(6, -2), new(0, 11), new(-6, -2)], new Color("94ccf4"));
                DrawLine(new(0, -9), new(-4, -2), Colors.White, 2);
            }
            DrawSetTransform(Vector2.Zero);
            if (!_state.KeyTaken) DrawKey(new(755, Mathf.Lerp(221, 625, _fall * _fall)));
        }
    }

    private void DrawBrokenWindow(Vector2 center, float phase)
    {
        DrawSetTransform(center);
        DrawColoredPolygon([new(-21, -16), new(5, -31), new(24, -9), new(15, 21), new(-12, 26)], new Color("050721"));
        for (int i = 0; i < 7; i++)
        {
            var ray = Vector2.Right.Rotated(i * Mathf.Tau / 7);
            DrawPolyline([ray * 17, ray * 32, ray * 39 + ray.Orthogonal() * 8, ray * 57], new Color("97d9fb"), 2, true);
            if (phase < 1)
            {
                var p = ray * (20 + phase * 70) + Vector2.Down * (phase * phase * 220);
                DrawColoredPolygon([p, p + ray * 16, p + ray.Orthogonal() * 7], new Color(.8f, .94f, 1, 1 - phase));
            }
        }
        DrawSetTransform(Vector2.Zero);
    }

    private readonly Texture2D _cassette = KitchenArt.Icon("cassette");
    private readonly Texture2D _key = KitchenArt.Icon("rusty_key");

    private void DrawCassette(Vector2 p) => DrawTextureRect(_cassette, new(p - new Vector2(40, 40), new(80, 80)), false);
    private void DrawKey(Vector2 p) => DrawTextureRect(_key, new(p - new Vector2(36, 36), new(72, 72)), false);
}
