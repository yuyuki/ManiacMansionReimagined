#if DEBUG
#nullable enable
using Godot;
using System;
using System.Linq;
using ManiacMansionReimagined.Core.Rooms;
using ManiacMansionReimagined.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private bool _testMode;

    private void ShowTestList(bool rooms)
    {
        if (!_testMode || !OS.IsDebugBuild()) return;
        _wheel.Hide();
        Silence();
        var panel = new PanelContainer { Name = "TestList", Size = new(1260, rooms ? 828 : 556) };
        var style = new StyleBoxFlat { BgColor = new("101b39fa"), BorderColor = new("536a98") };
        style.SetBorderWidthAll(3);
        style.SetCornerRadiusAll(22);
        style.SetContentMarginAll(22);
        panel.AddThemeStyleboxOverride("panel", style);
        panel.Position = (_modal.Size - panel.Size) / 2;
        _modal.AddChild(panel);
        void Cleanup()
        {
            _modal.Hidden -= Cleanup;
            panel.QueueFree();
        }
        _modal.Hidden += Cleanup;
        var layout = new VBoxContainer();
        panel.AddChild(layout);
        var title = new Label { Text = TextFor(rooms ? "test.teleport" : "test.chest"), HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 32);
        title.Modulate = new Color("ffcd59");
        layout.AddChild(title);
        var grid = new GridContainer { Columns = 4, SizeFlagsVertical = SizeFlags.ExpandFill };
        layout.AddChild(grid);
        grid.AddThemeConstantOverride("h_separation", 10);
        grid.AddThemeConstantOverride("v_separation", 7);
        void Add(string id, string label, Action choose, bool preview = false, string? icon = null)
        {
            var button = new Button { Name = id, Text = label, CustomMinimumSize = new(280, 60) };
            button.AddThemeFontSizeOverride("font_size", 22);
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            button.Alignment = HorizontalAlignment.Left;
            if (rooms)
            {
                button.Modulate = new Color(preview ? "bdcbe6" : "63efde");
                if (preview) button.TooltipText = TextFor("test.preview");
            }
            else
            {
                button.Icon = InventoryGrid.Icon(icon ?? id);
                button.ExpandIcon = true;
                button.AddThemeConstantOverride("icon_max_width", 42);
            }
            grid.AddChild(button);
            button.Pressed += () =>
            {
                _modal.Hide();
                CancelCommand();
                choose();
            };
        }
        if (rooms)
        {
            foreach (string file in ResourceLoader.ListDirectory("res://scenes/rooms").Order())
            {
                if (!file.StartsWith("room_") || !file.EndsWith(".tscn")) continue;
                string id = file[5..^5];
                var destination = id switch
                {
                    "01" => (_yard, OpeningFence.YardFeet), "44" => (_fence, OpeningFence.FenceFeet),
                    "03" => (_lounge, new Vector2(760, 790)), "04" => (_dungeon, JailPosition(_active)),
                    "05" => (_library, new Vector2(250, 790)),
                    "07" => (_kitchen, KitchenLanding), "08" => (_basement, new Vector2(250, 790)),
                    "10" => (_hall, HallLanding), _ => (null, Vector2.Zero)
                };
                Add("Room" + id, id + " · " + TextFor("test." + id), () =>
                {
                    if (destination.Item1 == null) { PreviewRoom(file); return; }
                    if (_hallState.Holder == _active) ReleaseStatue();
                    if (destination.Item1 == CurrentRoom) Place(_party[_active], CurrentRoom, destination.Item2, Orientation.Front);
                    else MoveThrough(destination.Item1, destination.Item2, Orientation.Front);
                }, destination.Item1 == null);
            }
        }
        else
        {
            string[] items = ["key", "parcel", "stamps", "letter", .. KitchenState.WorldItems, "cassette", "rusty_key", "badge", "glowing_key", "tools"];
            foreach (string item in items)
            {
                Add(item, item == "cassette" ? TextFor("test.blankTape") : InventoryText("kitchen.item." + item), () => GrantTestItem(item));
                if (item == "cassette")
                {
                    Add("recordedTape", TextFor("test.recordedTape"), () => GrantTestItem(item, 25), icon: item);
                    Add("otherTape", TextFor("test.otherTape"), () => GrantTestItem(item, 44), icon: item);
                }
            }
        }
        var back = new Button { Text = TextFor("test.back"), CustomMinimumSize = new(0, 48) };
        back.AddThemeFontSizeOverride("font_size", 22);
        back.Pressed += _modal.Hide;
        layout.AddChild(back);
    }

    private void PreviewRoom(string file)
    {
        var preview = GD.Load<PackedScene>("res://scenes/rooms/" + file).Instantiate<Control>();
        preview.ZIndex = 150;
        AddChild(preview);
        preview.GetNode<AudioStreamPlayer>("MansionMusic").Stop();
        var back = new Button { Text = TextFor("test.back"), Position = new(20, 20), CustomMinimumSize = new(180, 60), ZIndex = 20 };
        preview.AddChild(back);
        ProcessMode = ProcessModeEnum.Disabled;
        preview.ProcessMode = ProcessModeEnum.Always;
        back.Pressed += () =>
        {
            ProcessMode = ProcessModeEnum.Inherit;
            preview.QueueFree();
            _modal.Show();
            ShowTestList(true);
        };
    }

    private void GrantTestItem(string item, int track = 0)
    {
        if (!_testMode || !OS.IsDebugBuild()) return;
        switch (item)
        {
            case "key": case "parcel": case "stamps": case "letter":
                _entrance.GrantTestItem(_active, item);
                RefreshYard();
                break;
            case "cassette": case "rusty_key": case "tools":
                _loungeState.GrantTestItem(_active, item, track);
                if (item == "cassette")
                {
                    GetNode<AudioStreamPlayer>("CassetteCall").Stop();
                    GetNode<AudioStreamPlayer>("CassetteOther").Stop();
                }
                RefreshLounge();
                UpdateMansionMusic();
                break;
            case "badge": case "glowing_key":
                _prisonState.GrantTestItem(_active, item);
                RefreshPrison();
                break;
            default:
                _kitchenState.GrantTestItem(_active, item);
                RefreshKitchen();
                break;
        }
        _selectedItem = null;
        ShowInventory();
    }
}
#endif
