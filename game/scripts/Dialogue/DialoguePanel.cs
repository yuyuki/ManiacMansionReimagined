#nullable enable
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using Godot;
using ManiacMansionReimagined.Application;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Infrastructure.Dialogue;

namespace ManiacMansionReimagined.Dialogue;

// Standalone pilot, deliberately separate from story progression until Ed's room exists.
public partial class DialoguePanel : PanelContainer
{
    private DialogueSettings _settings = DialogueSettings.Load();
    private NpcMemory _memory = new();
    private CancellationTokenSource? _pending;
    private VBoxContainer _body = null!;
    private Func<string, string> _text = null!;
    private string _player = "";
    private string _language = "fr";
    private const string MemoryPath = "user://npc-pilot-memory.json";
    public event Action? Closed;

    public void Open(Func<string, string> text, string player, string language)
    {
        _text = text;
        _player = player;
        _language = language;
        _settings = DialogueSettings.Load();
        _memory = new();
        if (Godot.FileAccess.FileExists(MemoryPath))
        {
            try
            {
                var entries = JsonSerializer.Deserialize<MemoryEntry[]>(Godot.FileAccess.GetFileAsString(MemoryPath));
                if (entries != null) _memory = NpcMemory.Restore(entries);
            }
            catch (JsonException) { GD.PushWarning("Invalid NPC pilot memory."); }
        }
        Build();
    }

    private void Build()
    {
        _body = new VBoxContainer();
        _body.AddThemeConstantOverride("separation", 12);
        AddChild(_body);
        var title = new Label { Text = _text("dialogue.title") };
        title.AddThemeFontSizeOverride("font_size", 32);
        _body.AddChild(title);
        var mode = new CheckButton { Text = _text("dialogue.ai"), ButtonPressed = _settings.EffectiveAi, Disabled = !_settings.AiAvailable };
        _body.AddChild(mode);
        var endpoint = Field("dialogue.endpoint", _settings.Endpoint);
        var model = Field("dialogue.model", _settings.Model);
        var key = Field("dialogue.key", "", true);
        endpoint.Editable = model.Editable = key.Editable = _settings.AiAvailable;
        var status = new Label();
        _body.AddChild(status);
        void Apply()
        {
            _settings.UseAi = mode.ButtonPressed && _settings.AiAvailable;
            _settings.Endpoint = endpoint.Text.Trim();
            _settings.Model = model.Text.Trim();
            _settings.ApiKey = key.Text;
            status.Text = _settings.Save() == Error.Ok ? _text("dialogue.saved") : _text("dialogue.error");
        }
        AddButton("dialogue.save", Apply);
        var test = AddButton("dialogue.test", async () =>
        {
            Apply();
            if (_pending != null) return;
            var pending = _pending = new CancellationTokenSource();
            status.Text = _text("dialogue.wait");
            try
            {
                bool ok = await _settings.TestAsync(pending.Token);
                if (!pending.IsCancellationRequested && IsInsideTree())
                    status.Text = _text(ok ? "dialogue.connected" : "dialogue.error");
            }
            finally { _pending = null; pending.Dispose(); }
        });
        test.Disabled = !_settings.AiAvailable;
        var history = new RichTextLabel { CustomMinimumSize = new Vector2(0, 170), BbcodeEnabled = false, ScrollFollowing = true };
        _body.AddChild(history);
        var input = Field("dialogue.message", "");
        input.MaxLength = 1000;
        var classic = AddButton("dialogue.classic", () =>
        {
            if (_pending != null) return;
            history.AddText("Ed: " + _text("dialogue.classicReply") + "\n");
            Record("", "fallback", status);
        });
        var send = AddButton("dialogue.send", async () =>
        {
            if (_pending != null || !_settings.EffectiveAi || string.IsNullOrWhiteSpace(input.Text)) return;
            Apply();
            var pending = _pending = new CancellationTokenSource();
            var message = input.Text;
            input.Text = "";
            history.AddText(_player + ": " + message + "\n");
            status.Text = _text("dialogue.wait");
            try
            {
                using var client = _settings.CreateClient();
                var options = new[] {
                    new DialogueOption("fallback", _text("dialogue.classicReply")),
                    new DialogueOption("greeting", _text("dialogue.greeting")),
                    new DialogueOption("suspicious", _text("dialogue.suspicious"))
                };
                var context = new DialogueContext(_language, "weird_ed", _player, "pilot", "pilot",
                    Array.Empty<string>(), Array.Empty<string>(), 0, 0);
                var use = new ChooseNpcReply(_settings.CreateModel(client, _text("dialogue.prompt")));
                var reply = await use.ExecuteAsync(context, _text("dialogue.personality"), message,
                    _memory, options, new HashSet<string>(), "fallback", pending.Token);
                if (!pending.IsCancellationRequested && IsInsideTree() && reply != null)
                {
                    history.AddText("Ed: " + reply.Text + "\n");
                    Record(message, reply.Id, status);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (ex is FormatException or InvalidOperationException)
            { if (IsInsideTree()) status.Text = _text("dialogue.error"); }
            finally { _pending = null; pending.Dispose(); }
        });
        void RefreshMode()
        {
            Apply();
            input.Editable = _settings.EffectiveAi;
            send.Disabled = !_settings.EffectiveAi;
        }
        mode.Toggled += _ => { _pending?.Cancel(); RefreshMode(); };
        input.Editable = _settings.EffectiveAi;
        send.Disabled = !_settings.EffectiveAi;
        AddButton("dialogue.close", () => { _pending?.Cancel(); Closed?.Invoke(); QueueFree(); });
    }

    private void Record(string message, string id, Label status)
    {
        _memory.Record("weird_ed", _player, new DialogueTurn(message, id));
        using var file = Godot.FileAccess.Open(MemoryPath, Godot.FileAccess.ModeFlags.Write);
        if (file == null) { status.Text = _text("dialogue.error"); return; }
        file.StoreString(JsonSerializer.Serialize(_memory.Snapshot()));
        status.Text = _text("dialogue.saved");
    }

    private LineEdit Field(string label, string value, bool secret = false)
    {
        _body.AddChild(new Label { Text = _text(label) });
        var field = new LineEdit { Text = value, Secret = secret };
        _body.AddChild(field);
        return field;
    }

    private Button AddButton(string label, Action action)
    {
        var button = new Button { Text = _text(label) };
        button.Pressed += action;
        _body.AddChild(button);
        return button;
    }

    public override void _ExitTree() => _pending?.Cancel();
}
