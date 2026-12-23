#nullable enable
using System;
using System.Collections.Generic;
using Godot;
using ManiacMansionReimagined.Characters;

namespace ManiacMansionReimagined.Animations;

/// <summary>F6 comparison of the same line and reactions from four sides.</summary>
public partial class ExpressionDemo : Node2D
{
    internal static readonly string[] Cast =
    [
        "bernard", "dave", "jeff", "michael", "razor", "wendy", "sandy", "syd",
        "dr_fred", "nurse_edna", "weird_ed", "green_tentacle", "purple_tentacle"
    ];
    private static readonly Orientation[] Directions =
        [Orientation.Front, Orientation.Right, Orientation.Back, Orientation.Left];
    private readonly List<CharacterView> _actors = new();
    private Translation _strings = null!;
    private int _index;
    private bool _english;
    private double _elapsed;
    private bool _paused;
    private bool _layoutSubscribed;

    public override void _Ready()
    {
        SetProcess(false);
        bool verify = Array.Exists(OS.GetCmdlineUserArgs(), arg => arg == "--verify-expressions");
        try
        {
            if (verify)
            {
                ExpressionChecks.Run(this);
                GD.Print("ExpressionCast: OK");
                GetTree().Quit();
                return;
            }
            _english = TranslationServer.GetLocale().StartsWith("en", StringComparison.OrdinalIgnoreCase);
            LoadActor();
            GetViewport().SizeChanged += Layout;
            _layoutSubscribed = true;
            Layout();
            SetProcess(true);
        }
        catch (Exception ex)
        {
            GD.PushError($"ExpressionCast: FAILED {ex}");
            if (verify) GetTree().Quit(1);
        }
    }

    public override void _ExitTree()
    {
        if (!_layoutSubscribed) return;
        GetViewport().SizeChanged -= Layout;
        _layoutSubscribed = false;
    }

    private void Layout()
    {
        var area = GetViewportRect().Size;
        var design = new Vector2(1900, 1024);
        Scale = Vector2.One * Mathf.Min(area.X / design.X, area.Y / design.Y);
        Position = (area - design * Scale) / 2;
    }

    internal static Translation Language(string language) =>
        GD.Load<Translation>($"res://localization/{language}.text.translation")
            ?? throw new InvalidOperationException($"Missing translation for {language}");

    internal static CharacterView Spawn(Node parent, string id, Orientation direction)
    {
        var scene = GD.Load<PackedScene>($"res://assets/sprites/{id}/{id}.tscn");
        var actor = new CharacterView { Rig = scene.Instantiate<Node2D>() };
        actor.AddChild(actor.Rig);
        parent.AddChild(actor);
        if (!actor.InitializeStationary(direction))
            throw new InvalidOperationException($"Cannot initialize {id}/{direction}");
        return actor;
    }

    private void LoadActor()
    {
        foreach (var actor in _actors) actor.QueueFree();
        _actors.Clear();
        _strings = Language(_english ? "en" : "fr");
        GetNode<Label>("Help").Text = _strings.GetMessage("expressions.help");
        foreach (var direction in Directions)
        {
            var actor = Spawn(this, Cast[_index], direction);
            actor.Position = new Vector2(290 + _actors.Count * 440, 825);
            _actors.Add(actor);
        }
        Restart();
    }

    private void Restart()
    {
        _elapsed = 0;
        _paused = false;
        foreach (var actor in _actors)
        {
            actor.CancelPlayback();
            if (actor.BeginDialogue(_strings.GetMessage("expressions.line")) == null)
                throw new InvalidOperationException($"Cannot speak: {Cast[_index]}");
        }
        Display("speak");
    }

    private void Display(string state)
    {
        var name = _actors[0].Rig!.Name;
        GetNode<Label>("Title").Text = $"{_index + 1} / {Cast.Length}    {name}    ·    {_strings.GetMessage("expressions." + state)}";
        GetNode<Label>("Line").Text = _actors[0].CurrentLine?.Text ?? "";
    }

    private void React(string action)
    {
        for (int i = 0; i < _actors.Count; i++)
            if (_actors[i].PlayClip(action, Directions[i], AnimationPriority.Action, ClipFallback.Refuse) != ClipRequestResult.Played)
                throw new InvalidOperationException($"Cannot play {Cast[_index]}/{action}");
        Display(action);
    }

    public override void _Process(double delta)
    {
        if (_paused) return;
        var before = _elapsed;
        _elapsed += delta;
        if (before < 2.5 && _elapsed >= 2.5)
        {
            foreach (var actor in _actors)
                if (actor.CurrentLine is { } line) actor.EndDialogue(line);
            Display("idle");
        }
        if (before < 3.2 && _elapsed >= 3.2) React("surprise");
        if (before < 4.1 && _elapsed >= 4.1) Display("idle");
        if (before < 4.9 && _elapsed >= 4.9) React("fear");
        if (before < 6.1 && _elapsed >= 6.1) Display("idle");
        if (_elapsed >= 7.0) Restart();
    }

    public override void _UnhandledKeyInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false } key || _actors.Count == 0) return;
        switch (key.Keycode)
        {
            case Key.Space:
                if (_paused) Restart();
                else
                {
                    _paused = true;
                    foreach (var actor in _actors) actor.CancelPlayback();
                    Display("idle");
                }
                break;
            case Key.Left:
            case Key.Right:
                _index = (_index + (key.Keycode == Key.Right ? 1 : -1) + Cast.Length) % Cast.Length;
                LoadActor();
                break;
            case Key.L:
                _english = !_english;
                LoadActor();
                break;
            default: return;
        }
        GetViewport().SetInputAsHandled();
    }
}
