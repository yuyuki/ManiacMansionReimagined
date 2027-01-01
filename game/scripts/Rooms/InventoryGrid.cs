#nullable enable
using System;
using System.Collections.Generic;
using Godot;

namespace ManiacMansionReimagined.Rooms;

internal sealed class InventoryGrid
{
    private const int Columns = 8, Rows = 3;
    private readonly TextureRect[] _icons = new TextureRect[Columns * Rows];
    private readonly string?[] _items = new string?[Columns * Rows];
    private readonly Label _name;
    private static readonly Texture2D Sheet = GD.Load<Texture2D>("res://assets/ui/inventory.svg");

    internal static Texture2D Icon(string item)
    {
        if (item is "tube" or "tools") return LoungeArt.Icon(item);
        int column = item switch { "key" => 0, "parcel" => 1, "stamps" => 2, "letter" => 3, _ => -1 };
        return column >= 0 ? new AtlasTexture { Atlas = Sheet, Region = new Rect2(column * 128, 0, 128, 128) } : KitchenArt.Icon(item);
    }

    internal InventoryGrid(Panel bag, Label name)
    {
        _name = name;
        var grid = new GridContainer { Name = "Slots", Columns = Columns, Position = new Vector2(28, 78) };
        grid.AddThemeConstantOverride("h_separation", 8);
        grid.AddThemeConstantOverride("v_separation", 10);
        bag.AddChild(grid);
        var normal = new StyleBoxFlat { BgColor = new Color("1b1027"), BorderColor = new Color("805395") };
        normal.SetBorderWidthAll(3);
        normal.SetCornerRadiusAll(14);
        var highlight = new StyleBoxFlat
        {
            BgColor = new Color("8850ac"), BorderColor = new Color("edbcff"),
            ShadowColor = new Color("a527ff"), ShadowSize = 5
        };
        highlight.SetBorderWidthAll(3);
        highlight.SetCornerRadiusAll(14);
        for (int i = 0; i < _icons.Length; i++)
        {
            var slot = new Panel { Name = $"Slot{i}", CustomMinimumSize = new Vector2(76, 76) };
            grid.AddChild(slot);
            slot.AddThemeStyleboxOverride("panel", normal);
            var icon = new TextureRect
            {
                Name = "Icon", Position = new Vector2(4, 4), Size = new Vector2(68, 68),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore
            };
            slot.AddChild(icon);
            _icons[i] = icon;
            int slotIndex = i;
            slot.GuiInput += input =>
            {
                if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && _items[slotIndex] is { } item)
                {
                    ItemSelected?.Invoke(item);
                    slot.AcceptEvent();
                }
            };
            slot.MouseEntered += () =>
            {
                if (icon.Texture == null) return;
                slot.AddThemeStyleboxOverride("panel", highlight);
                _name.Text = slot.AccessibilityName;
            };
            slot.MouseExited += () =>
            {
                slot.AddThemeStyleboxOverride("panel", normal);
                _name.Text = "";
            };
        }
    }

    internal event Action<string>? ItemSelected;

    internal void Refresh(IEnumerable<string> items, Func<string, string> translate)
    {
        _name.Text = "";
        int index = 0;
        foreach (var item in items)
        {
            _items[index] = item;
            var icon = _icons[index++];
            icon.StretchMode = item == "cassette"
                ? TextureRect.StretchModeEnum.KeepAspectCentered : TextureRect.StretchModeEnum.Scale;
            icon.Texture = Icon(item);
            var slot = icon.GetParent<Panel>();
            slot.AccessibilityName = translate(item switch
            {
                "key" or "parcel" or "stamps" or "letter" => $"yard.{item}",
                _ => $"kitchen.item.{item}"
            });
        }
        for (; index < _icons.Length; index++)
        {
            _items[index] = null;
            _icons[index].Texture = null;
            var slot = _icons[index].GetParent<Panel>();
            slot.AccessibilityName = "";
        }
    }
}
