#nullable enable
using System;
using System.Linq;
using System.Threading;
using Godot;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Infrastructure.Dialogue;

namespace ManiacMansionReimagined.Dialogue;

internal record SaveEntry(string Path, string Label, string Tooltip);

public partial class DialoguePanel : PanelContainer
{
    private CancellationTokenSource? _pending;
    private readonly VBoxContainer _body = new();
    private Func<string, string> _text = null!;
    private DialogueSettings _settings = null!;
    public event Action? Closed;

    public void ClosePanel()
    {
        if (IsQueuedForDeletion()) return;
        Cancel();
        QueueFree();
        Closed?.Invoke();
    }

    private void Cancel()
    {
        var pending = _pending;
        _pending = null;
        pending?.Cancel();
    }

    private void Finish(CancellationTokenSource pending)
    {
        if (_pending == pending) _pending = null;
        pending.Dispose();
    }

    internal void Setup(Func<string, string> text, DialogueSettings settings)
    {
        _settings = settings;
        _text = text;
    }

    private void LayoutBody(int padding, int separation, VBoxContainer? content = null)
    {
        var margin = new MarginContainer();
        foreach (var side in new[] { "left", "right", "top", "bottom" })
            margin.AddThemeConstantOverride("margin_" + side, padding);
        AddChild(margin);
        margin.AddChild(content ?? _body);
        (content ?? _body).AddThemeConstantOverride("separation", separation);
    }

    private static StyleBoxFlat MenuStyle(string fill, string border, int radius = 14)
    {
        var style = new StyleBoxFlat { BgColor = new Color(fill), BorderColor = new Color(border) };
        style.SetCornerRadiusAll(radius);
        style.SetBorderWidthAll(3);
        style.ContentMarginLeft = style.ContentMarginRight = 20;
        return style;
    }

    private static void StyleMenuInteraction(Button button)
    {
        button.MouseDefaultCursorShape = CursorShape.PointingHand;
        button.AddThemeStyleboxOverride("hover", MenuStyle("25466c", "95ddfb"));
        button.AddThemeStyleboxOverride("pressed", MenuStyle("15444e", "63efde"));
        button.AddThemeStyleboxOverride("hover_pressed", MenuStyle("15444e", "63efde"));
        button.AddThemeColorOverride("font_pressed_color", new Color("79f4df"));
        button.AddThemeColorOverride("font_hover_pressed_color", new Color("79f4df"));
    }

    private Button MenuButton(Control parent, string id, Action action, string? shortcut = null)
    {
        var button = new Button
        {
            Name = id, Text = _text("menu." + id), CustomMinimumSize = new(0, 68),
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        button.AddThemeFontSizeOverride("font_size", 27);
        button.AddThemeStyleboxOverride("normal", MenuStyle("192c50", "465d87"));
        StyleMenuInteraction(button);
        button.Pressed += action;
        parent.AddChild(button);
        if (shortcut != null)
        {
            button.Alignment = HorizontalAlignment.Left;
            var hint = new Label
            {
                Text = shortcut, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore
            };
            hint.AddThemeStyleboxOverride("normal", MenuStyle("0c162e", "0c162e", 8));
            hint.AddThemeColorOverride("font_color", new Color("ffcd59"));
            button.AddChild(hint);
            hint.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterRight);
            hint.OffsetRight = -20;
            hint.OffsetLeft = -98;
            hint.OffsetTop = -21;
            hint.OffsetBottom = 21;
        }
        return button;
    }

    internal HBoxContainer OptionTabs { get; private set; } = null!;

    internal void Options(DialogueSlots slots, Action start, Func<SaveEntry[]?> listSaves,
        Action<string> load, Action<string> delete, Action save, bool canSave, Action quit)
    {
        Name = "Options";
        Theme = new Theme { DefaultFontSize = 22 };
        CustomMinimumSize = new(760, 0);
        SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        GrowHorizontal = GrowVertical = GrowDirection.Both;
        AddThemeStyleboxOverride("panel", MenuStyle("101b39fa", "536a98", 26));
        var layout = new VBoxContainer();
        LayoutBody(30, 20, layout);
        var title = new Label { Text = _text("menu.options") };
        title.AddThemeFontOverride("font", GD.Load<Font>("res://assets/fonts/Bungee-Regular.ttf"));
        title.AddThemeFontSizeOverride("font_size", 40);
        title.Modulate = new Color("ffcd59");
        layout.AddChild(title);
        var tabs = OptionTabs = new HBoxContainer { Name = "Tabs" };
        tabs.AddThemeConstantOverride("separation", 14);
        layout.AddChild(tabs);
        var game = new VBoxContainer { Name = "Game" };
        game.AddThemeConstantOverride("separation", 16);
        layout.AddChild(game);
        var saves = new VBoxContainer { Name = "Saves", Visible = false };
        layout.AddChild(saves);
        _body.Name = "AI";
        _body.Hide();
        _body.AddThemeConstantOverride("separation", 10);
        layout.AddChild(_body);
        void SelectPage(bool ai)
        {
            saves.Hide();
            tabs.Show();
            title.Text = _text("menu.options");
            game.Visible = !ai;
            _body.Visible = ai;
            if (ai && _body.GetChildCount() == 0) Settings(slots);
            ResetSize();
        }
        var group = new ButtonGroup();
        var first = MenuButton(tabs, "game", () => SelectPage(false));
        var second = MenuButton(tabs, "ai", () => SelectPage(true));
        first.ToggleMode = second.ToggleMode = true;
        first.ButtonGroup = second.ButtonGroup = group;
        first.ButtonPressed = true;
        MenuButton(game, "new", start).Alignment = HorizontalAlignment.Left;
        var refresh = SaveList(saves, listSaves, load, delete);
        var loadButton = MenuButton(game, "load", () =>
        {
            tabs.Hide();
            game.Hide();
            title.Text = _text("menu.saves");
            saves.Show();
            refresh();
            ResetSize();
        });
        loadButton.Alignment = HorizontalAlignment.Left;
        loadButton.TooltipText = _text("menu.quickLoad");
        MenuButton(game, "save", save, "F5").Disabled = !canSave;
        MenuButton(saves, "back", () =>
        {
            SelectPage(false);
            first.GrabFocus();
        });
        layout.AddChild(new HSeparator());
        var footer = new HBoxContainer();
        layout.AddChild(footer);
        var confirmation = MenuConfirmation("QuitConfirmation", "menu.quit");
        confirmation.DialogText = _text("menu.quitConfirm");
        confirmation.Confirmed += quit;
        var quitButton = AddButton("menu.quit", () => confirmation.PopupCentered(), footer);
        footer.AddSpacer(false);
        var close = AddButton("dialogue.close", ClosePanel, footer);
        foreach (var button in new[] { quitButton, close })
        {
            button.CustomMinimumSize = new(160, 60);
            button.AddThemeFontSizeOverride("font_size", 26);
            button.AddThemeStyleboxOverride("normal", MenuStyle("263b60", "263b60"));
            StyleMenuInteraction(button);
        }
        ResetSize();
        first.GrabFocus();
    }

    private ConfirmationDialog MenuConfirmation(string name, string action)
    {
        var caption = _text(action);
        var dialog = new ConfirmationDialog
        {
            Name = name, Title = caption, OkButtonText = caption, MinSize = new(680, 180),
            Transparent = true, TransparentBg = true
        };
        var frame = MenuStyle("101b39", "db6878", 24);
        frame.ExpandMarginTop = 64;
        dialog.AddThemeStyleboxOverride("embedded_border", frame);
        dialog.AddThemeConstantOverride("title_height", 64);
        dialog.AddThemeConstantOverride("close_h_offset", 40);
        dialog.AddThemeConstantOverride("close_v_offset", 42);
        dialog.AddThemeFontOverride("title_font", GD.Load<Font>("res://assets/fonts/Bungee-Regular.ttf"));
        dialog.AddThemeFontSizeOverride("title_font_size", 32);
        dialog.AddThemeColorOverride("title_color", new Color("ffcd59"));
        var panel = new StyleBoxEmpty();
        panel.SetContentMarginAll(24);
        dialog.AddThemeStyleboxOverride("panel", panel);
        dialog.AddThemeConstantOverride("buttons_separation", 20);
        var message = dialog.GetLabel();
        message.HorizontalAlignment = HorizontalAlignment.Center;
        message.AddThemeFontSizeOverride("font_size", 25);

        static StyleBoxFlat ButtonStyle(string fill, string border)
        {
            var style = MenuStyle(fill, border);
            style.ContentMarginTop = style.ContentMarginBottom = 12;
            style.ContentMarginLeft = style.ContentMarginRight = 34;
            return style;
        }

        var ok = dialog.GetOkButton();
        var cancel = dialog.GetCancelButton();
        cancel.Text = _text("dialogue.cancel");
        foreach (var button in new[] { ok, cancel })
        {
            button.MouseDefaultCursorShape = CursorShape.PointingHand;
            button.AddThemeFontSizeOverride("font_size", 26);
            button.AddThemeStyleboxOverride("focus", ButtonStyle("00000000", "ffcd59"));
        }
        ok.AddThemeColorOverride("font_color", Colors.White);
        ok.AddThemeStyleboxOverride("normal", ButtonStyle("922f45", "ff8490"));
        ok.AddThemeStyleboxOverride("hover", ButtonStyle("b63a50", "ffb3bb"));
        ok.AddThemeStyleboxOverride("pressed", ButtonStyle("701e35", "ff8490"));
        cancel.AddThemeStyleboxOverride("normal", ButtonStyle("192c50", "465d87"));
        cancel.AddThemeStyleboxOverride("hover", ButtonStyle("25466c", "95ddfb"));
        cancel.AddThemeStyleboxOverride("pressed", ButtonStyle("15444e", "63efde"));
        AddChild(dialog);
        return dialog;
    }

    private Action SaveList(VBoxContainer saves, Func<SaveEntry[]?> listSaves, Action<string> load, Action<string> delete)
    {
        saves.AddThemeConstantOverride("separation", 16);
        var scroll = new ScrollContainer
        {
            CustomMinimumSize = new(0, 360), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            FollowFocus = true
        };
        saves.AddChild(scroll);
        var rows = new VBoxContainer { Name = "Rows", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        rows.AddThemeConstantOverride("separation", 10);
        scroll.AddChild(rows);
        var remove = MenuConfirmation("DeleteConfirmation", "menu.delete");
        SaveEntry? selected = null;
        void Refresh()
        {
            foreach (var child in rows.GetChildren())
            {
                rows.RemoveChild(child);
                child.QueueFree();
            }
            var entries = listSaves();
            if (entries is not { Length: > 0 })
            {
                rows.AddChild(new Label { Text = _text(entries == null ? "menu.error" : "menu.empty") });
                return;
            }
            foreach (var entry in entries)
            {
                var row = new HBoxContainer();
                rows.AddChild(row);
                var open = MenuButton(row, "load", () => load(entry.Path));
                open.Text = entry.Label;
                open.TooltipText = entry.Tooltip;
                var trash = MenuButton(row, "delete", () =>
                {
                    selected = entry;
                    remove.DialogText = string.Format(_text("menu.deleteConfirm"), entry.Label);
                    remove.PopupCentered();
                });
                trash.TooltipText = trash.Text;
                trash.Text = "";
                trash.Icon = GD.Load<Texture2D>("res://assets/ui/trash.svg");
                trash.IconAlignment = HorizontalAlignment.Center;
                trash.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
            }
        }
        remove.Confirmed += () =>
        {
            if (selected == null) return;
            delete(selected.Path);
            Refresh();
        };
        return Refresh;
    }

    private void Settings(DialogueSlots slots)
    {
        var status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new(0, 34) };
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        var selector = new OptionButton();
        for (int i = 1; i <= 3; i++) selector.AddItem(string.Format(_text("dialogue.slot"), i));
        selector.Select((slots.Active ?? 1) - 1);
        row.AddChild(selector);
        void SlotButton(string id, Func<bool> execute)
        {
            var button = new Button { Text = _text("dialogue." + id), CustomMinimumSize = new(0, 52) };
            button.Pressed += () =>
            {
                Cancel();
                status.Text = _text(execute() ? "dialogue.done" : "dialogue.slotError");
            };
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            row.AddChild(button);
        }
        SlotButton("load", () => slots.Load(selector.Selected + 1));
        SlotButton("store", () => slots.Save(selector.Selected + 1));
        SlotButton("reset", () => { slots.NewGame(); return true; });
        _body.AddChild(row);
        _body.AddChild(status);
        if (!_settings.AiAvailable) return;
        var mode = new CheckButton { Text = _text("dialogue.ai"), ButtonPressed = _settings.EffectiveAi, Disabled = !_settings.AiAvailable };
        _body.AddChild(mode);
        var endpoint = Field("dialogue.endpoint", _settings.Endpoint);
        var key = Field("dialogue.key", _settings.ApiKey, true);
        var models = new OptionButton { Name = "loadedModels", Visible = false, FitToLongestItem = false };
        _body.AddChild(models);
        models.ItemSelected += index => _settings.PreferredModel = models.GetItemText((int)index);
        void Apply()
        {
            Cancel();
            if (_settings.Endpoint != endpoint.Text.Trim()) _settings.PreferredModel = null;
            _settings.Endpoint = endpoint.Text.Trim();
            _settings.ApiKey = key.Text;
            _settings.UseAi = mode.ButtonPressed && _settings.Valid;
            var saved = _settings.Save() == Error.Ok;
            status.Text = saved && (!mode.ButtonPressed || _settings.Valid) ? _text("dialogue.saved") : _text("dialogue.error");
        }
        var actions = new HBoxContainer();
        actions.AddThemeConstantOverride("separation", 12);
        _body.AddChild(actions);
        async void RefreshModels(bool testing)
        {
            Cancel();
            var pending = _pending = new CancellationTokenSource();
            if (testing) status.Text = _text("dialogue.wait");
            try
            {
                var loaded = await _settings.TestAsync(pending.Token);
                if (pending.IsCancellationRequested || !IsInsideTree()) return;
                models.Clear();
                models.Visible = loaded is { Length: > 1 };
                if (loaded == null)
                {
                    if (testing) status.Text = _text("dialogue.error");
                    return;
                }
                if (models.Visible)
                {
                    foreach (var id in loaded) models.AddItem(id);
                    models.Select(Math.Max(0, Array.IndexOf(loaded, _settings.PreferredModel)));
                }
                status.Text = loaded.Length switch
                {
                    0 => _text("dialogue.noModel"),
                    1 => string.Format(_text("dialogue.connected"), loaded[0]),
                    _ => _text("dialogue.model")
                };
            }
            finally { Finish(pending); }
        }
        AddButton("dialogue.test", () =>
        {
            Apply();
            RefreshModels(true);
        }, actions).SizeFlagsHorizontal = SizeFlags.ExpandFill;
        AddButton("dialogue.save", Apply, actions).SizeFlagsHorizontal = SizeFlags.ExpandFill;
        void Edited(string _)
        {
            Cancel();
            models.Hide();
            status.Text = "";
        }
        endpoint.TextChanged += Edited;
        key.TextChanged += Edited;
        _body.MoveChild(row, -1);
        _body.MoveChild(status, -1);
        RefreshModels(false);
    }

    internal void Talk(DialogueSlots slots, Func<DialogueContext?> current, Action<bool> onTurn, EdProfile ed)
    {
        if (current() is not { } initial) { ClosePanel(); return; }
        SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft);
        GrowVertical = GrowDirection.Begin;
        MinimumSizeChanged += () => OffsetTop = -GetCombinedMinimumSize().Y;
        Theme = new Theme { DefaultFont = GD.Load<Font>("res://assets/fonts/Nunito-ExtraBold.ttf"), DefaultFontSize = 36 };
        AddThemeStyleboxOverride("panel", new StyleBoxTexture
        {
            Texture = new GradientTexture2D
            {
                FillTo = Vector2.Down,
                Gradient = new Gradient
                {
                    Offsets = [0, .28f, 1],
                    Colors = [new Color("06091b00"), new Color("06091bce"), new Color("040719fa")]
                }
            },
            ContentMarginLeft = 36, ContentMarginRight = 36, ContentMarginTop = 52, ContentMarginBottom = 36
        });
        AddChild(_body);
        _body.AddThemeConstantOverride("separation", 10);
        var player = initial.PlayerCharacterId;
        var memory = slots.Memory;
        var header = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        _body.AddChild(header);
        var answer = new Label
        {
            Name = "Answer", SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        answer.AddThemeColorOverride("font_color", new Color("ffb69e"));
        answer.AddThemeConstantOverride("outline_size", 7);
        header.AddChild(answer);
        var history = new RichTextLabel
        {
            Name = "History", SizeFlagsVertical = SizeFlags.ExpandFill,
            ScrollActive = true, ScrollFollowing = true, VerticalAlignment = VerticalAlignment.Bottom
        };
        _body.AddChild(history);
        history.AddThemeColorOverride("default_color", new Color("fff3e1"));
        history.AddThemeConstantOverride("outline_size", 6);
        history.AddThemeConstantOverride("line_separation", 0);
        history.AddThemeConstantOverride("paragraph_separation", 0);
        var status = new Label();
        status.AddThemeFontSizeOverride("font_size", 26);
        header.AddChild(status);
        var actions = new HBoxContainer { Visible = false };
        var choices = CreateChoices();
        _body.AddChild(choices);
        _body.AddChild(actions);
        void Line(string speaker, string message, string color)
        {
            history.PushColor(new Color(color));
            history.AddText(string.Format(_text("line"), _text(speaker), ""));
            history.Pop();
            history.AddText(message);
        }
        bool hasHistory = false;
        void Display(DialogueTurn turn)
        {
            if (hasHistory) history.AddText("\n");
            hasHistory = true;
            var message = turn.IsClassic() ? ed.Line("choice." + turn.Choice) : turn.PlayerMessage;
            if (message.Length > 0)
            {
                Line(player, message, "83ffdf");
                history.Newline();
            }
            var reply = turn.Language == initial.Language && turn.Wording != null ? turn.Wording : ed.Line(turn.ReplyId);
            Line(EdProfile.Id, reply, "ffb69e");
            answer.Text = string.Format(_text("line"), _text(EdProfile.Id), reply);
        }
        foreach (var turn in memory.Recent(EdProfile.Id, player, int.MaxValue)) Display(turn);

        var bullet = GD.Load<Texture2D>("res://assets/ui/dialogue-bullet.svg");
        var pointer = GD.Load<Texture2D>("res://assets/ui/dialogue-pointer.svg");
        int hovered = -1;
        void Highlight(int index)
        {
            if (index == hovered) return;
            if (hovered >= 0) choices.SetItemIcon(hovered, bullet);
            hovered = index;
            if (index >= 0) choices.SetItemIcon(index, pointer);
        }
        choices.MouseExited += () => Highlight(-1);
        void RefreshChoices(DialogueContext ctx)
        {
            hovered = -1;
            choices.Clear();
            foreach (var id in ed.Choices(ctx, memory).Keys.Append("goodbye"))
                choices.SetItemMetadata(choices.AddItem(ed.Line("choice." + id), bullet), id);
        }
        RefreshChoices(initial);

        void Commit(DialogueContext ctx, DialogueOption reply, string message, string? choice, bool free = false)
        {
            if (!IsInsideTree() || IsQueuedForDeletion() || slots.Memory != memory || current() is not { } now
                || !NarrativeGuard.IsCurrent(ctx, now)) return;
            if (free && !ed.FreeOptions(now, memory).Any(o => o.Intent == reply.Intent && o.Id == reply.Id)) return;
            var turn = DialogueTurn.Accepted(message, reply, ctx.Language, choice) with { Classic = !free };
            bool dismiss = ed.EndsVisit(turn, memory.Relation(EdProfile.Id, player).After(choice));
            if (dismiss)
                turn = turn with { ReplyId = ed.Farewell, Wording = ed.Line(ed.Farewell), Topic = free ? "closure" : null, Pending = null };
            memory.Record(EdProfile.Id, player, turn);
            Display(turn);
            status.Text = slots.Active is int slot && !slots.Save(slot) ? _text("dialogue.slotError") : "";
            if (dismiss) ClosePanel();
            onTurn(dismiss);
            if (!dismiss && current() is { } updated) RefreshChoices(updated);
        }

        void Choose(int index)
        {
            if (!choices.Visible || _pending != null || index < 0 || index >= choices.ItemCount) return;
            var id = choices.GetItemMetadata(index).AsString();
            if (id == "goodbye") { ClosePanel(); return; }
            if (current() is { } ctx && ed.Choices(ctx, memory).TryGetValue(id, out var reply))
                Commit(ctx, reply, ed.Line("choice." + id), id);
        }
        choices.ItemClicked += (index, _, button) =>
        {
            if (button == (long)MouseButton.Left) Choose((int)index);
        };
        choices.GuiInput += input =>
        {
            if (input is InputEventMouseMotion motion)
                Highlight(choices.GetItemAtPosition(motion.Position, true));
            if (input.IsActionPressed("ui_accept") && choices.GetSelectedItems() is [var index])
                Choose(index);
        };
        var resize = HistoryToggle(header, history);
        void ShowAi(bool ai)
        {
            choices.Visible = answer.Visible = !ai;
            history.Visible = resize.Visible = actions.Visible = ai;
        }
        if (_settings.AiAvailable)
        {
            var mode = new Button { Name = "mode", Text = _text("dialogue.mode"), CustomMinimumSize = new(62, 46) };
            header.AddChild(mode);
            mode.TooltipText = _text("dialogue.ai");
            mode.ToggleMode = true;
            mode.ButtonPressed = _settings.EffectiveAi && _settings.Valid;
            mode.AddThemeFontSizeOverride("font_size", 25);
            mode.AddThemeColorOverride("font_pressed_color", new Color("83ffdf"));
            var input = new LineEdit
            {
                PlaceholderText = _text("dialogue.message"), MaxLength = 1000,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            input.AddThemeColorOverride("font_placeholder_color", new Color("c3cae0"));
            actions.AddChild(input);
            async void Send()
            {
                if (_pending != null || !mode.ButtonPressed || !_settings.EffectiveAi || !_settings.Valid
                    || string.IsNullOrWhiteSpace(input.Text) || current() is not { } ctx) return;
                var pending = _pending = new CancellationTokenSource();
                string message = input.Text.Trim();
                input.Editable = false;
                status.Text = _text("dialogue.wait");
                try
                {
                    using var client = _settings.CreateClient();
                    var use = new ChooseNpcReply(_settings.CreateModel(client, ed.Prompt));
                    var reply = await use.ForEdAsync(ctx, message, memory, ed, pending.Token);
                    if (pending.IsCancellationRequested || !IsInsideTree() || IsQueuedForDeletion()
                        || slots.Memory != memory || current() is not { } now || !NarrativeGuard.IsCurrent(ctx, now)) return;
                    if (reply == null || reply.Id == "fallback")
                    {
                        mode.SetPressedNoSignal(false);
                        Switch(false);
                        status.Text = _text("dialogue.error");
                        return;
                    }
                    Commit(ctx, reply, message, ed.SocialChoice(reply.Intent), free: true);
                    input.Text = "";
                }
                catch (OperationCanceledException) { }
                finally
                {
                    if (_pending == pending && IsInsideTree()) input.Editable = true;
                    Finish(pending);
                }
            }
            input.TextSubmitted += _ => Send();
            var send = AddButton("dialogue.send", Send, actions);
            send.TooltipText = send.Text;
            send.Text = "";
            send.Icon = GD.Load<Texture2D>("res://assets/ui/dialogue-send.svg");
            send.IconAlignment = HorizontalAlignment.Center;
            send.CustomMinimumSize = new(72, 60);
            send.MouseDefaultCursorShape = CursorShape.PointingHand;
            actions.AddThemeConstantOverride("separation", 0);
            var underline = new StyleBoxFlat
            {
                BgColor = new Color("0c1530b8"), BorderColor = new Color("87caff"),
                BorderWidthBottom = 3, ContentMarginLeft = 14, ContentMarginRight = 14
            };
            foreach (var state in new[] { "normal", "read_only" })
                input.AddThemeStyleboxOverride(state, underline);
            input.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());
            foreach (var state in new[] { "normal", "hover", "pressed" })
                send.AddThemeStyleboxOverride(state, underline);
            void Switch(bool ai)
            {
                Cancel();
                input.Editable = true;
                ShowAi(ai);
                if (ai) input.GrabFocus();
                else choices.GrabFocus();
            }
            mode.Toggled += ai =>
            {
                if (ai && !_settings.Valid)
                {
                    mode.SetPressedNoSignal(false);
                    status.Text = _text("dialogue.error");
                    return;
                }
                Switch(ai);
                _settings.UseAi = ai;
                status.Text = _settings.Save() == Error.Ok ? "" : _text("dialogue.error");
            };
            Switch(mode.ButtonPressed);
        }
        else
        {
            ShowAi(false);
            choices.GrabFocus();
        }
        var close = AddButton("dialogue.close", ClosePanel, header);
        close.TooltipText = close.Text;
        close.Text = "";
        close.Icon = close.GetThemeIcon("close", "Window");
        close.CustomMinimumSize = new(48, 46);
        foreach (var child in header.GetChildren().OfType<Button>())
        {
            child.MouseDefaultCursorShape = CursorShape.PointingHand;
            var normal = new StyleBoxFlat { BgColor = new Color("10172dde") };
            normal.SetCornerRadiusAll(22);
            child.AddThemeStyleboxOverride("normal", normal);
            child.AddThemeStyleboxOverride("pressed", normal);
        }
    }

    private Button HistoryToggle(HBoxContainer header, RichTextLabel history)
    {
        var resize = new Button { Name = "ResizeHistory", ToggleMode = true, CustomMinimumSize = new(48, 46) };
        header.AddChild(resize);
        var arrow = new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://assets/ui/dialogue-chevron.svg"),
            MouseFilter = MouseFilterEnum.Ignore,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        resize.AddChild(arrow);
        arrow.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        void ResizeHistory(bool expanded)
        {
            var height = history.GetThemeFont("normal_font").GetHeight(history.GetThemeFontSize("normal_font_size"));
            history.CustomMinimumSize = new(0, Mathf.Ceil(height) * (expanded ? 8 : 4));
            arrow.FlipV = !expanded;
            resize.TooltipText = _text(expanded ? "dialogue.collapse" : "dialogue.expand");
        }
        resize.Toggled += ResizeHistory;
        ResizeHistory(false);
        return resize;
    }

    private static ItemList CreateChoices()
    {
        var choices = new ItemList
        {
            Name = "Choices", AutoHeight = true, AllowReselect = true,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        var empty = new StyleBoxEmpty();
        foreach (var state in new[] { "panel", "focus", "hovered", "selected", "selected_focus", "cursor", "cursor_unfocused", "hovered_selected", "hovered_selected_focus" })
            choices.AddThemeStyleboxOverride(state, empty);
        choices.AddThemeColorOverride("guide_color", Colors.Transparent);
        choices.AddThemeConstantOverride("v_separation", 12);
        choices.AddThemeConstantOverride("icon_margin", 16);
        choices.AddThemeConstantOverride("outline_size", 7);
        choices.AddThemeColorOverride("font_color", new Color("87caff"));
        choices.AddThemeColorOverride("font_hovered_color", new Color("ffe078"));
        choices.AddThemeColorOverride("font_selected_color", new Color("ffe078"));
        return choices;
    }

    private LineEdit Field(string label, string value, bool secret = false)
    {
        _body.AddChild(new Label { Text = _text(label) });
        var field = new LineEdit { Text = value, Secret = secret };
        _body.AddChild(field);
        return field;
    }

    private Button AddButton(string label, Action action, HBoxContainer? actions = null, string? caption = null)
    {
        var button = new Button { Name = label.Split('.')[^1], Text = caption ?? _text(label), CustomMinimumSize = new(0, actions == null ? 52 : 46) };
        button.Pressed += action;
        if (actions == null) _body.AddChild(button);
        else actions.AddChild(button);
        return button;
    }

    public override void _ExitTree() => Cancel();
}
