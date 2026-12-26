#nullable enable
using System;
using System.Collections.Generic;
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

    private void LayoutBody(int padding, int separation)
    {
        var margin = new MarginContainer();
        foreach (var side in new[] { "left", "right", "top", "bottom" })
            margin.AddThemeConstantOverride("margin_" + side, padding);
        AddChild(margin);
        margin.AddChild(_body);
        _body.AddThemeConstantOverride("separation", separation);
    }

    internal void Settings(DialogueSlots slots, Action quit)
    {
        void SettingsActions()
        {
            var actions = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
            _body.AddChild(actions);
            actions.AddThemeConstantOverride("separation", 20);
            foreach (var button in new[] { AddButton("dialogue.close", ClosePanel, actions), AddButton("menu.quit", quit, actions) })
            {
                button.CustomMinimumSize = new(200, 60);
                button.AddThemeFontSizeOverride("font_size", 26);
            }
        }

        Position = new(510, 120);
        Size = new(880, 820);
        LayoutBody(24, 10);
        Theme = new Theme { DefaultFontSize = 22 };
        var background = new StyleBoxFlat { BgColor = new Color("122040fa"), BorderColor = new Color("58668c") };
        background.SetCornerRadiusAll(18);
        background.SetBorderWidthAll(3);
        AddThemeStyleboxOverride("panel", background);
        var title = new Label { Text = _text("dialogue.title") };
        title.AddThemeFontSizeOverride("font_size", 32);
        _body.AddChild(title);
        var status = new Label();
        var row = new HBoxContainer();
        _body.AddChild(row);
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
            row.AddChild(button);
        }
        SlotButton("load", () => slots.Load(selector.Selected + 1));
        SlotButton("store", () => slots.Save(selector.Selected + 1));
        SlotButton("reset", () => { slots.NewGame(); return true; });
        _body.AddChild(status);
        if (!_settings.AiAvailable)
        {
            SettingsActions();
            return;
        }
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
        AddButton("dialogue.save", Apply);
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
        });
        void Edited(string _)
        {
            Cancel();
            models.Hide();
            status.Text = "";
        }
        endpoint.TextChanged += Edited;
        key.TextChanged += Edited;
        SettingsActions();
        RefreshModels(false);
    }

    internal void Talk(DialogueSlots slots, Func<DialogueContext?> current, Action<bool> onTurn, EdProfile ed)
    {
        if (current() is not { } initial) { ClosePanel(); return; }
        // Four lines of history plus the header, actions and padding.
        const int compactHeight = 240;
        SetAnchorsPreset(LayoutPreset.BottomWide);
        OffsetLeft = 190;
        OffsetRight = -190;
        OffsetBottom = -48;
        LayoutBody(8, 4);
        Theme = new Theme { DefaultFontSize = 20 };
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
        var actions = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        actions.AddThemeConstantOverride("separation", 10);
        _body.AddChild(actions);
        bool hasHistory = false;
        void Display(DialogueTurn turn)
        {
            if (hasHistory) history.AddText("\n");
            hasHistory = true;
            var message = turn.Choice == null || turn.Topic != null ? turn.PlayerMessage : ed.Line("choice." + turn.Choice);
            if (message.Length > 0) history.AddText(string.Format(_text("line"), _text(player), message) + "\n");
            var reply = turn.Language == initial.Language && turn.Wording != null ? turn.Wording : ed.Line(turn.ReplyId);
            history.AddText(string.Format(_text("line"), _text(EdProfile.Id), reply));
        }
        foreach (var turn in memory.Recent(EdProfile.Id, player, int.MaxValue)) Display(turn);

        DialogueOption[] Options(DialogueContext ctx) => ed.Options(ctx, memory.Relation(EdProfile.Id, player));
        void Commit(DialogueContext ctx, DialogueOption reply, string message, string? choice, bool free = false)
        {
            if (!IsInsideTree() || IsQueuedForDeletion() || slots.Memory != memory || current() is not { } now
                || !NarrativeGuard.IsCurrent(ctx, now)) return;
            if (free ? !ed.FreeOptions(now, memory).Any(o => o.Intent == reply.Intent && o.Id == reply.Id)
                     : NarrativeGuard.Resolve(reply.Id, Options(now)) == null) return;
            var turn = DialogueTurn.Accepted(message, reply, ctx.Language, choice);
            bool dismiss = ed.EndsVisit(turn, memory.Relation(EdProfile.Id, player).After(choice));
            if (dismiss)
                turn = turn with { ReplyId = ed.Farewell, Wording = ed.Line(ed.Farewell), Topic = free ? "closure" : null, Pending = null };
            memory.Record(EdProfile.Id, player, turn);
            Display(turn);
            status.Text = slots.Active is int slot && !slots.Save(slot) ? _text("dialogue.slotError") : "";
            if (dismiss) ClosePanel();
            onTurn(dismiss);
        }

        var choices = new List<Button>();
        foreach (var id in ed.Choices(Options(initial)))
        {
            choices.Add(AddButton("dialogue.choice." + id, () =>
            {
                if (_pending == null && current() is { } ctx)
                    Commit(ctx, ed.Classic(id, Options(ctx)), ed.Line("choice." + id), id);
            }, actions, ed.Line("choice." + id)));
        }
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
            Button send = null!;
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
            send = AddButton("dialogue.send", Send, actions);
            void Switch(bool ai)
            {
                Cancel();
                input.Editable = true;
                input.Visible = send.Visible = ai;
                foreach (var button in choices) button.Visible = !ai;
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
            OffsetTop = OffsetBottom - (expanded ? compactHeight * 2 : compactHeight);
            arrow.FlipV = !expanded;
            resize.TooltipText = _text(expanded ? "dialogue.collapse" : "dialogue.expand");
        }
        resize.Toggled += ResizeHistory;
        ResizeHistory(false);
        AddButton("dialogue.cancel", ClosePanel, actions);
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
