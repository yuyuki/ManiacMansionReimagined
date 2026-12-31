using Godot;
using ManiacMansionReimagined.Core.Rooms;

namespace ManiacMansionReimagined.Rooms;

internal partial class LibraryLayer : Node2D
{
    internal static readonly Vector2 Threshold = new(105, 605);
    internal static readonly Vector2 Landing = new(195, 660);
    private float _swing, _target, _slide;
    internal bool LoungeReady => _swing >= 1;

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

    internal static YardDetails? Hit(Vector2 point, LoungeState state)
    {
        if (new Rect2(0, 170, 175, 470).HasPoint(point))
            return new("returnDoor", new(105, 425), Landing);
        if (state.PanelOpen && state.TapeAvailable && Tape.HasPoint(point))
            return new("cassette", Tape.GetCenter(), new(570, 690));
        if (Panel.HasPoint(point))
            return new("panel", Panel.GetCenter(), new(570, 690));
        return null;
    }

    internal void Refresh(LoungeState state)
    {
        if (_state == null) _slide = state.PanelOpen ? 1 : 0;
        _state = state;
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
        if (_slide <= 0) return;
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
