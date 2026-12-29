#nullable enable
using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

/// <summary>Stateful, native-canvas overlays and hit regions for room 07.</summary>
internal partial class KitchenLayer : Node2D
{
    private KitchenState _state = null!;
    private bool _hallDoorOpen;
    private static readonly Texture2D Spill = GD.Load<Texture2D>("res://assets/rooms/kitchen_spill.svg");
    internal static YardDetails? Hit(Vector2 point, KitchenState state)
    {
        if (new Rect2(8, 118, 191, 555).HasPoint(point))
            return new("kitchenDoor", new(100, 442), Opening.KitchenLanding);
        if (new Rect2(1327, 118, 201, 555).HasPoint(point))
            return new("diningDoor", new(1446, 445), new(1315, 661));
        if (state.FridgeOpen)
        {
            if (state.IsAvailable("cheese") && new Rect2(1120, 301, 60, 70).HasPoint(point))
                return new("cheese", new(1149, 362), new(1112, 685));
            if (state.IsAvailable("lettuce") && new Rect2(1191, 297, 66, 74).HasPoint(point))
                return new("lettuce", new(1224, 364), new(1112, 685));
            if (state.IsAvailable("bottles") && new Rect2(1122, 382, 76, 78).HasPoint(point))
                return new("bottles", new(1151, 412), new(1112, 685));
            if (state.IsAvailable("pepsi") && new Rect2(1199, 374, 50, 85).HasPoint(point))
                return new("pepsi", new(1224, 412), new(1112, 685));
        }
        if (state.IsAvailable("flashlight") && new Rect2(224, 413, 90, 45).HasPoint(point))
            return new("flashlight", new(270, 436), new(294, 709));
        if (state.IsAvailable("batteries") && new Rect2(487, 421, 62, 38).HasPoint(point))
            return new("batteries", new(518, 434), new(515, 709));
        if (state.IsAvailable("envelope") && new Rect2(611, 435, 95, 25).HasPoint(point))
            return new("envelope", new(661, 438), new(693, 710));
        if (state.MicrowaveOpen && state.EnvelopeInMicrowave && new Rect2(344, 287, 67, 52).HasPoint(point))
            return new("envelope", new(388, 305), new(396, 701));
        if (state.MicrowaveOpen && state.WaterJarInMicrowave && new Rect2(411, 283, 37, 56).HasPoint(point))
            return new("jar", new(422, 310), new(396, 701));
        if (state.IsAvailable("jar") && new Rect2(973, 393, 54, 53).HasPoint(point))
            return new("jar", new(1000, 420), new(1018, 710));
        if (state.IsAvailable("chainsaw") && (new Rect2(598, 276, 96, 75).HasPoint(point) ||
            new Rect2(631, 351, 30, 55).HasPoint(point)))
            return new("chainsaw", new(646, 340), new(689, 700));
        if (state.FridgeOpen && (new Rect2(1130, 446, 74, 13).HasPoint(point)
            || new Rect2(1152, 459, 16, 77).HasPoint(point)
            || new Rect2(1140, 533, 75, 10).HasPoint(point)
            || new Rect2(1179, 543, 16, 32).HasPoint(point)
            || new Rect2(1140, 575, 111, 19).HasPoint(point)))
            return new("blood", point);
        if (new Rect2(1130, 594, 188, 85).HasPoint(point))
            return new("blood", new(1220, 650));
        if (new Rect2(709, 188, 323, 183).HasPoint(point))
            return new("window", new(894, 367));
        if (new Rect2(806, 379, 148, 83).HasPoint(point))
            return new("faucet", new(891, 433), new(922, 700));
        if (new Rect2(496, 292, 103, 126).HasPoint(point))
            return new("knives", new(551, 406), new(559, 700));
        if (state.MicrowaveOpen && new Rect2(262, 254, 67, 115).HasPoint(point))
            return new("microwave", new(395, 355), new(396, 701));
        if (new Rect2(319, 263, 160, 97).HasPoint(point))
            return new("microwave", new(395, 355), new(396, 701));
        if (new Rect2(312, 436, 165, 195).HasPoint(point))
            return new("stove", new(393, 621), new(393, 720));
        if (new Rect2(1072, 239, 230, 391).HasPoint(point))
            return new("fridge", new(1180, 615), new(1090, 735));
        return null;
    }

    internal void Refresh(KitchenState state, bool hallDoorOpen)
    {
        _state = state;
        _hallDoorOpen = hallDoorOpen;
        QueueRedraw();
    }

    private float _hall, _dining, _fridge, _oven, _time;
    internal bool HallReady => _hall >= 1;
    private Texture2D Background => GetParent<RoomView>().Texture;

    public override void _Process(double delta)
    {
        if (_state == null) return;
        float dt = (float)delta;
        bool changed = Swing(ref _hall, _hallDoorOpen, dt) | Swing(ref _dining, _state.DiningDoorOpen, dt)
            | Swing(ref _fridge, _state.FridgeOpen, dt) | Swing(ref _oven, _state.MicrowaveOpen, dt);
        if (!changed && (!IsVisibleInTree() || !_state.FaucetOn && !_state.MicrowaveOn
            && !(_state.MicrowaveOpen && _state.JarHot))) return;
        _time = (_time + dt) % 60;
        QueueRedraw();
    }

    private static bool Swing(ref float value, bool open, float dt)
    {
        float next = Mathf.MoveToward(value, open ? 1 : 0, dt * 3);
        if (next == value) return false;
        value = next;
        return true;
    }

    public override void _Draw()
    {
        if (_state == null) return;
        Door(false, _hall);
        Door(true, _dining);
        if (_fridge > 0) Fridge();
        if (_oven > 0 || _state.MicrowaveOn) Microwave();

        if (_state.IsAvailable("chainsaw")) Item("chainsaw", new(596, 275, 101, 135));
        if (_state.IsAvailable("flashlight"))
        {
            ContactShadow(269, 452, 44);
            Item("flashlight", new(224, 394, 92, 77));
        }
        if (_state.IsAvailable("batteries"))
        {
            ContactShadow(517, 453, 28);
            Item("batteries", new(488, 421, 58, 38));
        }
        if (_state.IsAvailable("envelope")) CounterEnvelope();
        if (_state.IsAvailable("jar")) Item("jar", new(974, 389, 52, 61));
        if (_state.FaucetOn) Water();
    }

    private void ContactShadow(float x, float y, float radius)
    {
        DrawSetTransform(new(x, y), 0, new(1, .09f));
        DrawCircle(Vector2.Zero, radius, new Color("21082277"));
        DrawCircle(Vector2.Zero, radius * .8f, new Color("13061899"));
        DrawSetTransform(Vector2.Zero);
    }

    private void CounterEnvelope()
    {
        // Project the unrotated paper corners onto the shallow worktop.
        Vector2[] corners = [new(629, 442), new(701, 445), new(688, 458), new(611, 455)];
        Vector2[] uv = [new(10, 31), new(118, 31), new(118, 99), new(10, 99)];
        Vector2 origin = KitchenArt.Region("envelope").Position;
        for (int i = 0; i < uv.Length; i++)
            uv[i] = (origin + (uv[i] - new Vector2(64, 64)).Rotated(Mathf.DegToRad(-8)) + new Vector2(64, 64))
                / KitchenArt.Sheet.GetSize();
        DrawSetTransform(new(1, 2));
        DrawColoredPolygon(corners, new Color("3c0d19bb"));
        DrawSetTransform(Vector2.Zero);
        DrawPolygon(corners, new Color[] { Colors.White }, uv, KitchenArt.Sheet);
        DrawLine(corners[3], corners[2], new Color("eed59c"), 1.5f, true);
    }

    private void Shade(Rect2 r, Color top, Color bottom) =>
        DrawPolygon(new Vector2[] { r.Position, new(r.End.X, r.Position.Y), r.End, new(r.Position.X, r.End.Y) },
            new Color[] { top, top, bottom, bottom });

    private void Item(string item, Rect2 rect)
    {
        Rect2 tile = KitchenArt.Region(item);
        DrawTextureRectRegion(KitchenArt.Sheet, new(rect.Position + new Vector2(2, 3), rect.Size), tile, new Color("06092188"));
        DrawTextureRectRegion(KitchenArt.Sheet, rect, tile);
    }

    // Reproject the painted front around a fixed vertical hinge.
    private void Panel(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float reach, float lift)
    {
        Vector2[] uv = [a, b, c, d];
        for (int i = 0; i < 4; i++) uv[i] /= Background.GetSize();
        Vector2 top = a + (b - a) * reach - Vector2.Down * lift;
        Vector2 bottom = d + (c - d) * reach + Vector2.Down * lift;
        DrawPolygon(new Vector2[] { a, top, bottom, d }, new Color[] { Colors.White }, uv, Background);
        DrawLine(top, bottom, new Color("10112b"), 3, true);
    }

    private void Door(bool right, float value)
    {
        // The approved backdrop already contains the fully open leaves.
        if (value >= 1) return;
        float closed = 1 - Mathf.SmoothStep(0, 1, value);
        float x = right ? 1536 : 0, sign = right ? -1 : 1;
        float edge = right ? 93 : 103;
        Vector2 hinge = new(x + sign * 36, 168), foot = new(hinge.X, 666);
        Vector2 top = new(x + sign * edge, 220), bottom = new(top.X, 622);
        Vector2 end = new(x + sign * 170, 197);
        Vector2[] uv = [hinge, top, bottom, foot];
        for (int i = 0; i < uv.Length; i++) uv[i] /= Background.GetSize();
        Vector2 handleEdge = top.Lerp(end, closed);
        Vector2 baseEdge = bottom.Lerp(new(end.X, 632), closed);
        DrawPolygon(new Vector2[] { hinge, handleEdge, baseEdge, foot }, new Color[] { Colors.White }, uv, Background);
        DrawLine(handleEdge, baseEdge, new Color("381108"), 3, true);
        // Keep the brass knob round when the leaf is seen face-on.
        Vector2 knob = handleEdge.Lerp(baseEdge, .56f) - new Vector2(sign * 13 * closed, 0);
        DrawCircle(knob, 13, new Color("421808"), true, -1, true);
        DrawCircle(knob, 11, new Color("ce6309"), true, -1, true);
        DrawCircle(knob + new Vector2(-1, -2), 9, new Color("ffbf16"), true, -1, true);
        DrawCircle(knob + new Vector2(-4, -5), 4, new Color("fff7a4"), true, -1, true);
    }

    private void Fridge()
    {
        float t = Mathf.SmoothStep(0, 1, _fridge);
        DrawRect(new Rect2(1114, 258, 173, 337), new Color("141632"));
        DrawRect(new Rect2(1119, 264, 164, 326), new Color("91b9d1"));
        DrawRect(new Rect2(1127, 276, 148, 303), new Color("385479"));
        for (int y = 278; y < 531; y += 87)
        {
            Shade(new(1127, y, 147, 79), new("233352"), new("6684a9"));
            Shade(new(1127, y + 79, 147, 8), new("acdbe9"), new("7a9ebe"));
            DrawLine(new(1120, y + 87), new(1280, y + 87), new Color("e6ffff"), 6);
        }
        Shade(new(1124, 545, 151, 37), new("c7edff"), new("6685ae"));
        DrawLine(new(1176, 553), new(1223, 553), new Color("39517a"), 5);
        // Liquid stays on the shelves and drawer after the glass is collected.
        DrawTexture(Spill, new(1113, 257));
        if (_state.IsAvailable("cheese")) Item("cheese", new(1124, 305, 55, 64));
        if (_state.IsAvailable("lettuce")) Item("lettuce", new(1194, 300, 62, 70));
        if (_state.IsAvailable("bottles")) Item("bottles", new(1124, 377, 75, 79));
        if (_state.IsAvailable("pepsi")) Item("pepsi", new(1198, 375, 51, 82));
        Panel(new(1287, 257), new(1113, 257), new(1113, 596), new(1287, 596), 1 - .94f * t, 11 * t);
    }

    private void Microwave()
    {
        bool on = _state.MicrowaveOn;
        DrawRect(new Rect2(331, 272, 112, 74), new Color("0c122a"));
        DrawRect(new Rect2(337, 277, 100, 62), new Color(on ? "e78d36" : "425379"));
        Shade(new(344, 282, 86, 49), new(on ? "ffcc65" : "151a35"), new(on ? "d76723" : "435370"));
        DrawSetTransform(new(387, 331), 0, new(1, .12f));
        DrawCircle(Vector2.Zero, 40, new Color("98afcd"));
        DrawSetTransform(Vector2.Zero);
        DrawLine(new(344, 335), new(432, 335), new Color("bacee7"), 4);
        if (_state.EnvelopeInMicrowave) Item("envelope", new(345, 298, 62, 42));
        if (_state.WaterJarInMicrowave) Item("waterJar", new(402, 287, 37, 48));
        if (_state.JarHot && _state.MicrowaveOpen)
        {
            for (int i = 0; i < 3; i++)
            {
                float phase = (_time + i / 3f) % 1;
                DrawCircle(new(421 + 4 * Mathf.Sin(phase * 9), 290 - phase * 19),
                    1 + phase * 2, new Color(1, 1, 1, .9f - phase * .9f));
            }
        }
        if (on)
        {
            DrawTextureRectRegion(Background, new(329, 268, 114, 83), new(329, 268, 114, 83), new Color(1, 1, 1, .6f));
            DrawRect(new Rect2(345, 285, 79, 53), new Color(1, .53f, .1f, .3f + .1f * Mathf.Sin(_time * 9)));
            DrawCircle(new(455, 284), 6, new Color("cfff52"));
        }
        float t = Mathf.SmoothStep(0, 1, _oven);
        float reach = Mathf.Cos(t * 2.08f);
        if (!on && Mathf.Abs(reach) > .01f)
            Panel(new(329, 268), new(443, 268), new(443, 351), new(329, 351), reach, 8 * t);
    }

    private void Water()
    {
        DrawLine(new(858, 411), new(858, 449), new Color("3188c8"), 7, true);
        DrawLine(new(857, 411), new(857, 449), new Color("96faff"), 4, true);
        for (int i = 0; i < 6; i++)
        {
            float t = (_time * 4 + i / 6f) % 1;
            DrawLine(new(858, 411 + 35 * t), new(858, 413 + 35 * t), Colors.White, 2);
            DrawCircle(new(858 + (i % 2 == 0 ? 1 : -1) * 14 * t, 449 - 23 * t * (1 - t)), 1.6f, new Color("adfaff"));
        }
    }
}
