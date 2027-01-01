using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class LoungeLayer : Node2D
{
    private LoungeState _state = null!;
    internal static readonly Vector2 HallLanding = new(165, 645);
    internal static readonly Vector2 LibraryLanding = new(1370, 645);
    internal static readonly Vector2 HallThreshold = new(80, 628);
    internal static readonly Vector2 LibraryThreshold = new(1458, 628);
    private float _hallSwing, _librarySwing, _hallTarget, _libraryTarget;
    internal bool HallReady => _hallSwing >= 1;
    internal bool LibraryReady => _librarySwing >= 1;

    internal void SetDoors(bool hall, bool library)
    {
        _hallTarget = hall ? 1 : 0;
        _libraryTarget = library ? 1 : 0;
        SetProcess(true);
    }

    internal static YardDetails? Hit(Vector2 point, LoungeState state)
    {
        if (new Rect2(0, 170, 125, 480).HasPoint(point))
            return new("loungeDoor", new(65, 430), HallLanding);
        if (new Rect2(1390, 170, 146, 480).HasPoint(point))
            return new("libraryDoor", new(1460, 430), LibraryLanding);
        if (new Rect2(180, 499, 160, 112).HasPoint(point))
            return new("cassettePlayer", new(244, 562), new(355, 730));
        if (state.RadioOpen && state.TubeInstalled && new Rect2(239, 412, 39, 48).HasPoint(point))
            return new("tube", new(259, 437), new(350, 652));
        if (new Rect2(213, 389, 97, 109).HasPoint(point) || state.RadioOpen && new Rect2(197, 410, 16, 54).HasPoint(point))
            return new("radio", new(277, 469), new(370, 680));
        if (!state.ChandelierBroken && !state.KeyTaken && new Rect2(802, 228, 52, 52).HasPoint(point))
            return new("hangingKey", new(828, 254), new(765, 780));
        if (!state.LeftWindowBroken && new Rect2(340, 190, 225, 330).HasPoint(point))
            return new("leftWindow", new(450, 370), new(460, 780));
        if (!state.RightWindowBroken && new Rect2(920, 190, 230, 330).HasPoint(point))
            return new("rightWindow", new(1035, 370), new(1030, 780));
        if (!state.ChandelierBroken && new Rect2(635, 88, 265, 250).HasPoint(point))
            return new("chandelier", new(765, 270), new(765, 780));
        if (state.ChandelierBroken && !state.KeyTaken && new Rect2(700, 590, 110, 75).HasPoint(point))
            return new("rustyKey", new(755, 625), new(830, 667));
        if (state.ChandelierBroken && new Rect2(565, 622, 365, 71).HasPoint(point))
            return new("debris", new(755, 654), new(840, 729));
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
        _hallSwing = Mathf.MoveToward(_hallSwing, _hallTarget, dt * 3);
        _librarySwing = Mathf.MoveToward(_librarySwing, _libraryTarget, dt * 3);
        if (_state.LeftWindowBroken) _left = Mathf.Min(1, _left + dt * 2);
        if (_state.RightWindowBroken) _right = Mathf.Min(1, _right + dt * 2);
        if (_state.ChandelierBroken) _fall = Mathf.Min(1, _fall + dt * 1.65f);
        QueueRedraw();
        SetProcess(_hallSwing != _hallTarget || _librarySwing != _libraryTarget
            || _state.PlayingCall || (_state.LeftWindowBroken && _left < 1) || (_state.RightWindowBroken && _right < 1)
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
        var background = GetParent<RoomView>().Texture;
        if (_hallSwing > 0)
            HallLayer.DrawLeaf(this, background, new(48, 204), new(105, 223), new(105, 610), new(48, 638), _hallSwing);
        if (_librarySwing > 0)
        {
            HallLayer.DrawLeaf(this, background, new(1424, 223), new(1459, 212), new(1459, 626), new(1424, 611), _librarySwing);
            HallLayer.DrawLeaf(this, background, new(1493, 201), new(1459, 212), new(1459, 626), new(1493, 640), _librarySwing);
        }
        DrawPlayer();
        LoungeArt.DrawRadio(this, _state.RadioOpen, _state.RadioOn, _state.TubeInstalled);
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
        }
        if (!_state.KeyTaken)
        {
            float fall = _state.ChandelierBroken ? _fall : 0;
            DrawSetTransform(new Vector2(828, 254).Lerp(new(755, 625), fall * fall),
                Mathf.Lerp(-Mathf.Pi / 4, 0, fall));
            DrawTextureRect(_key, new(-18, -18, 36, 36), false);
            DrawSetTransform(Vector2.Zero);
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

    private readonly Texture2D _deck = GD.Load<Texture2D>("res://assets/ui/cassette_deck.png");
    private readonly Texture2D _key = KitchenArt.Icon("rusty_key");

    private void DrawPlayer()
    {
        // The deck window is transparent. Mask the cabinet handle behind it.
        DrawRect(new Rect2(198, 518, 82, 52), new Color("100d19"));
        DrawTextureRect(_deck, new Rect2(193, 503, 134, 83), false);
        if (_state.DrawerOpen)
        {
            DrawColoredPolygon([new(201, 553), new(279, 553), new(286, 576), new(194, 576)], new Color("10192c"));
            DrawPolyline([new(201, 553), new(194, 576), new(286, 576), new(279, 553)], new Color("ffbf64"), 2, true);
            DrawRect(new Rect2(193, 576, 94, 8), new Color("472426"));
            DrawLine(new(224, 579), new(256, 579), new Color("f6ae45"), 3);
        }
        else if (!_state.TapeInserted)
        {
            DrawRect(new Rect2(202, 522, 75, 43), new Color("253048"));
            DrawColoredPolygon([new(204, 523), new(232, 523), new(215, 564), new(204, 564)], new Color("38455c"));
            DrawLine(new(224, 558), new(256, 558), new Color("e4a449"), 3);
        }
        if (_state.TapeInserted)
        {
            DrawTextureRect(KitchenArt.Tape, new Rect2(201, 521, 77, 47), false);
            DrawCircle(new(285, 519), 3, new Color(_state.PlayerOn ? "44ff99" : "f29238"), true, -1, true);
        }
    }
}
