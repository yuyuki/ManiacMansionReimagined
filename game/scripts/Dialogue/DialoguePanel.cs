#nullable enable
using System;
using System.Linq;
using System.Threading;
using Godot;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Infrastructure.Dialogue;

namespace ManiacMansionReimagined.Dialogue;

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

    private Button MenuButton(Control parent, string id, Action action, string? shortcut = null)
    {
        var button = new Button
        {
            Name = id, Text = _text("menu." + id), CustomMinimumSize = new(0, 68),
            SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseDefaultCursorShape = CursorShape.PointingHand
        };
        button.AddThemeFontSizeOverride("font_size", 27);
        button.AddThemeStyleboxOverride("normal", MenuStyle("192c50", "465d87"));
        button.AddThemeStyleboxOverride("hover", MenuStyle("25466c", "95ddfb"));
        button.AddThemeStyleboxOverride("pressed", MenuStyle("15444e", "63efde"));
        button.AddThemeStyleboxOverride("hover_pressed", MenuStyle("15444e", "63efde"));
        button.AddThemeColorOverride("font_pressed_color", new Color("79f4df"));
        button.AddThemeColorOverride("font_hover_pressed_color", new Color("79f4df"));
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

    internal void Options(DialogueSlots slots, Action start, Action load, Action save, bool canSave, Action quit)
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
        var tabs = new HBoxContainer { Name = "Tabs" };
        tabs.AddThemeConstantOverride("separation", 14);
        layout.AddChild(tabs);
        var game = new VBoxContainer { Name = "Game" };
        game.AddThemeConstantOverride("separation", 16);
        layout.AddChild(game);
        _body.Name = "AI";
        _body.Hide();
        _body.AddThemeConstantOverride("separation", 10);
        layout.AddChild(_body);
        void SelectPage(bool ai)
        {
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
        MenuButton(game, "load", load, "F6");
        MenuButton(game, "save", save, "F5").Disabled = !canSave;
        layout.AddChild(new HSeparator());
        var footer = new HBoxContainer();
        layout.AddChild(footer);
        var confirmation = new ConfirmationDialog
        {
            Name = "QuitConfirmation", Title = _text("menu.quit"),
            DialogText = _text("menu.quitConfirm"), OkButtonText = _text("menu.quit")
        };
        confirmation.GetCancelButton().Text = _text("dialogue.cancel");
        confirmation.Confirmed += quit;
        AddChild(confirmation);
        var quitButton = AddButton("menu.quit", () => confirmation.PopupCentered(), footer);
        footer.AddSpacer(false);
        var close = AddButton("dialogue.close", ClosePanel, footer);
        foreach (var button in new[] { quitButton, close })
        {
            button.CustomMinimumSize = new(160, 60);
            button.AddThemeFontSizeOverride("font_size", 26);
            button.AddThemeStyleboxOverride("normal", MenuStyle("263b60", "263b60"));
        }
        ResetSize();
        first.GrabFocus();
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
        const int compactHeight = 240;
        SetAnchorsPreset(LayoutPreset.BottomWide);
        OffsetLeft = 190;
        OffsetRight = -190;
        OffsetBottom = -48;
        LayoutBody(8, 4);
        Theme = new Theme { DefaultFontSize = 20 };
        AddThemeStyleboxOverride("panel", new StyleBoxFlat { BgColor = new Color("0d1426ed") });
        var player = initial.PlayerCharacterId;
        var memory = slots.Memory;
        var header = new HBoxContainer();
        _body.AddChild(header);
        header.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>("res://assets/sprites/weird_ed/parts/head.png"),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new(46, 46)
        });
        header.AddChild(new Label { Text = _text(EdProfile.Id) });
        var history = new RichTextLabel
        {
            Name = "History", SizeFlagsVertical = SizeFlags.ExpandFill,
            ScrollActive = true, ScrollFollowing = true
        };
        _body.AddChild(history);
        var status = new Label { SizeFlagsHorizontal = SizeFlags.ExpandFill, HorizontalAlignment = HorizontalAlignment.Right };
        var actions = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End, Visible = false };
        actions.AddThemeConstantOverride("separation", 10);
        var choices = new ItemList
        {
            Name = "Choices", AutoHeight = true,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        choices.AddThemeConstantOverride("v_separation", 6);
        choices.AddThemeColorOverride("font_color", Colors.White);
        choices.AddThemeColorOverride("font_hovered_color", new Color("ffcd59"));
        _body.AddChild(choices);
        _body.AddChild(actions);
        bool hasHistory = false;
        void Display(DialogueTurn turn)
        {
            if (hasHistory) history.AddText("\n");
            hasHistory = true;
            var message = turn.IsClassic() ? ed.Line("choice." + turn.Choice) : turn.PlayerMessage;
            if (message.Length > 0) history.AddText(string.Format(_text("line"), _text(player), message) + "\n");
            var reply = turn.Language == initial.Language && turn.Wording != null ? turn.Wording : ed.Line(turn.ReplyId);
            history.AddText(string.Format(_text("line"), _text(EdProfile.Id), reply));
        }
        foreach (var turn in memory.Recent(EdProfile.Id, player, int.MaxValue)) Display(turn);

        void RefreshChoices(DialogueContext ctx)
        {
            choices.Clear();
            foreach (var id in ed.Choices(ctx, memory).Keys.Append("goodbye"))
                choices.SetItemMetadata(choices.AddItem(ed.Line("choice." + id)), id);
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
            if (input.IsActionPressed("ui_accept") && choices.GetSelectedItems() is [var index])
                Choose(index);
        };
        if (_settings.AiAvailable)
        {
            var mode = new CheckButton { Text = _text("dialogue.ai"), ButtonPressed = _settings.EffectiveAi && _settings.Valid };
            header.AddChild(mode);
            var input = new LineEdit
            {
                PlaceholderText = _text("dialogue.message"), MaxLength = 1000,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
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
            AddButton("dialogue.send", Send, actions);
            AddButton("dialogue.cancel", ClosePanel, actions);
            void Switch(bool ai)
            {
                Cancel();
                input.Editable = true;
                choices.Visible = !ai;
                actions.Visible = ai;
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
        header.AddChild(status);
        var resize = new Button { Name = "ResizeHistory", ToggleMode = true, CustomMinimumSize = new(48, 46) };
        header.AddChild(resize);
        var arrow = new TextureRect
        {
            Texture = resize.GetThemeIcon("arrow", "OptionButton"),
            MouseFilter = MouseFilterEnum.Ignore,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered
        };
        resize.AddChild(arrow);
        arrow.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        void ResizeHistory(bool expanded)
        {
            var extra = choices.Visible ? choices.GetCombinedMinimumSize().Y - 46 : 0;
            OffsetTop = OffsetBottom - (expanded ? compactHeight * 2 : compactHeight) - extra;
            arrow.FlipV = !expanded;
            resize.TooltipText = _text(expanded ? "dialogue.collapse" : "dialogue.expand");
        }
        resize.Toggled += ResizeHistory;
        choices.MinimumSizeChanged += () => ResizeHistory(resize.ButtonPressed);
        choices.VisibilityChanged += () => ResizeHistory(resize.ButtonPressed);
        ResizeHistory(false);
        if (!_settings.AiAvailable) choices.GrabFocus();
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
