using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class LibraryLayer : Node2D
{
    internal static readonly Vector2 Threshold = new(105, 605);
    internal static readonly Vector2 Landing = new(195, 660);
    // Five actor bands (three players and two visitors) can reach 4 * 16 + 9 = 73.
    private readonly LibraryLighting _lighting = new() { Name = "Lighting", ZIndex = 75 };
    private float _swing, _target, _slide;
    internal bool LoungeReady => _swing >= 1;

    public override void _Ready() => AddChild(_lighting);

    internal void SetDoor(bool open)
    {
        _target = open ? 1 : 0;
        SetProcess(true);
    }

    public override void _Process(double delta)
    {
        _swing = Mathf.MoveToward(_swing, _target, (float)delta * 3);
        float end = _state?.PanelOpen == true ? 1 : 0;
        _slide = Mathf.MoveToward(_slide, end, (float)delta * 4);
        QueueRedraw();
        SetProcess(_swing != _target || _slide != end);
    }

    private static readonly Rect2 Panel = new(460, 464, 72, 84);
    private static readonly Rect2 Tape = new(465, 502, 62, 40);
    private LoungeState _state = null!;

    internal bool IsIlluminated(Vector2 point) => _lighting.IsIlluminated(point);

    internal YardDetails? Hit(Vector2 point)
    {
        if (new Rect2(0, 170, 175, 470).HasPoint(point))
            return new("returnDoor", new(105, 425), Landing);
        var target = PropAt(point);
        // The input event may arrive before the next cursor update (especially on touch).
        return target is { } prop && _lighting.IsIlluminated(prop.Contact, point) ? prop : null;
    }

    private YardDetails? PropAt(Vector2 point)
    {
        if (_state.PanelOpen && _state.TapeAvailable && Tape.HasPoint(point))
            return new("cassette", Tape.GetCenter(), new(570, 690));
        if (Panel.HasPoint(point))
            return new("panel", Panel.GetCenter(), new(570, 690));
        if (new Rect2(222, 251, 65, 344).HasPoint(point))
            return new("lampLeft", new(255, 456), new(352, 655));
        if (new Rect2(1353, 251, 67, 153).HasPoint(point) || new Rect2(1377, 404, 18, 68).HasPoint(point))
            return new("lampRight", new(1387, 450), new(1289, 652));
        if (new Rect2(1229, 495, 73, 47).HasPoint(point))
            return new("phone", new(1264, 515), new(1160, 685));
        if (new Rect2(770, 503, 107, 79).HasPoint(point))
            return new("notice", new(822, 544), new(922, 706));
        if (new Rect2(628, 100, 305, 514).HasPoint(point) || new Rect2(567, 91, 365, 55).HasPoint(point))
            return new("libraryStairs", new(643, 478), new(550, 660));
        if (new Rect2(1225, 234, 86, 66).HasPoint(point))
            return new("plant", new(1265, 266), new(1160, 685));
        if (new Rect2(1302, 476, 209, 152).HasPoint(point) || new Rect2(1398, 404, 103, 74).HasPoint(point))
            return new("armchair", new(1383, 550), new(1260, 725));
        return null;
    }

    private bool _lit;

    internal void Refresh(LoungeState state, bool torchOn)
    {
        if (_state == null) _slide = state.PanelOpen ? 1 : 0;
        _state = state;
        _lit = state.LibraryLit(torchOn);
        _lighting.Refresh(state.LeftLampOn, state.RightLampOn, torchOn);
        SetProcess(true);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_state == null) return;
        if (_swing > 0)
        {
            var background = GetParent<RoomView>().Texture;
            HallLayer.DrawLeaf(this, background, new(62, 204), new(112, 220), new(112, 601), new(62, 622), _swing);
            HallLayer.DrawLeaf(this, background, new(151, 231), new(112, 220), new(112, 601), new(151, 586), _swing);
        }
        if (_slide > 0) DrawPanel();
        LibraryArt.Draw(this, _state.LeftLampOn, _state.RightLampOn, _lit, _state.PhoneRepaired);
    }

    private void DrawPanel()
    {
        DrawRect(Panel, new Color("200d14"));
        DrawRect(Panel.Grow(-7), new Color("431b12"));
        if (_state.TapeAvailable) DrawTextureRect(KitchenArt.Tape, Tape, false);

        // The panel slides behind the adjoining woodwork.
        var offset = new Vector2(Mathf.Round(Panel.Size.X * _slide), 0);
        var remaining = Panel.Size - offset;
        if (remaining.X > 0)
            DrawTextureRectRegion(GetParent<RoomView>().Texture,
                new Rect2(Panel.Position + offset, remaining), new Rect2(Panel.Position, remaining));
    }
}
