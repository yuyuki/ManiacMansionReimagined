#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godot;
using ManiacMansionReimagined.Core.Dialogue;
using ManiacMansionReimagined.Core.Rooms;
using Orientation = ManiacMansionReimagined.Animations.Orientation;

namespace ManiacMansionReimagined;

public partial class Opening
{
    private ColorRect _menu = null!;
    private Control _commands = null!;
    private Label _status = null!;

    private void SetupMenu()
    {
        _menu = new ColorRect
        {
            Name = "Menu", Color = new Color("070b20b8"), Size = Size, Visible = false, ZIndex = 105
        };
        AddChild(_menu);
        _commands = new Control { Name = "Commands", Size = new(420, 416) };
        _commands.Position = (Size - _commands.Size) / 2;
        _menu.AddChild(_commands);
        void Command(string id, int row, Action action) =>
            MakeButton(_commands, id, 0, row * 86, 420, 72, action);
        Command("new", 0, () => ReplaceGame(null, new()));
        Command("save", 1, SaveGame);
        Command("load", 2, LoadGame);
        Command("options", 3, ShowOptions);
        Command("quit", 4, QuitGame);
        _status = Caption(_menu, (int)_commands.Position.Y + 435, 24);
        _menu.GuiInput += input =>
        {
            if (_dialoguePanel == null && input is InputEventMouseButton { Pressed: true })
            {
                _menu.AcceptEvent();
                _menu.Hide();
            }
        };
        _menu.VisibilityChanged += () =>
        {
            if (_stage != OpeningStage.Room) return;
            _yard.ProcessMode = _fence.ProcessMode = _menu.Visible ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
        };
    }

    private void ShowMenu()
    {
        if (_stage == OpeningStage.Room)
        {
            _hover.Hide();
            _touchConsumed = true;
        }
        foreach (var button in _commands.GetChildren().OfType<Button>())
            button.Text = TextFor($"menu.{button.Name}");
        _commands.GetNode<Button>("save").Disabled = _stage != OpeningStage.Room || _exiting || _playing
            || _visitPhase is not (VisitPhase.Home or VisitPhase.Waiting);
        _status.Text = "";
        _commands.Show();
        _menu.Show();
        _menu.MoveToFront();
        _commands.GetNode<Button>("options").GrabFocus();
    }

    private void QuitGame()
    {
        GetNode<AudioStreamPlayer>("Exterior").Stop();
        GetTree().Quit();
    }

    private void ShowOptions()
    {
        bool returnToMenu = _menu.Visible;
        if (!returnToMenu)
        {
            _modal.Hide();
            ShowMenu();
        }
        _commands.Hide();
        _status.Hide();
        var panel = OpenPanel(options: true)!;
        panel.Closed += () =>
        {
            _status.Show();
            if (returnToMenu) ShowMenu();
            else _menu.Hide();
        };
        panel.Settings(_dialogues, QuitGame);
    }

    private sealed record PlayerState(string Id, bool Yard, float X, float Y);
    private sealed record GameState(int Version, PlayerState[] Players, int Active, YardEntrance.State Yard,
        MemoryEntry[] Conversations, bool EdWaiting, double VisitTime);

    private static string SavePath => ProjectSettings.GlobalizePath("user://opening-save.json");

    private void SaveGame()
    {
        var players = _party.Select((actor, i) => new PlayerState(_team[i], _yard.IsAncestorOf(actor),
            actor.Position.X, actor.Position.Y)).ToArray();
        var state = new GameState(1, players, _active, _entrance.Snapshot(), _dialogues.Memory.Snapshot(),
            _visitPhase == VisitPhase.Waiting, _visitTime);
        try
        {
            File.WriteAllText(SavePath + ".tmp", JsonSerializer.Serialize(state));
            File.Move(SavePath + ".tmp", SavePath, true);
            _status.Text = TextFor("menu.saved");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _status.Text = TextFor("menu.error");
        }
    }

    private void LoadGame()
    {
        try
        {
            var state = JsonSerializer.Deserialize<GameState>(File.ReadAllText(SavePath));
            if (state is not { Version: 1, Players.Length: PartySize, Active: >= 0 and < PartySize,
                Yard.Mail: not null, Yard.Strong: not null, Conversations: not null }
                || state.Players.Any(p => p == null || !Cast.Contains(p.Id)
                    || !GetNode<Rooms.RoomView>(p.Yard ? "Yard" : "Fence").Projection().TryMapClick(p.X, p.Y, out _, out _))
                || state.Players[0].Id != Cast[0] || state.Players.Select(p => p.Id).Distinct().Count() != PartySize)
                throw new JsonException();
            ReplaceGame(state, NpcMemory.Restore(state.Conversations));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            _status.Text = TextFor("menu.error");
        }
    }

    private void ReplaceGame(GameState? state, NpcMemory memory)
    {
        Callable.From(() =>
        {
            var next = GD.Load<PackedScene>(SceneFilePath).Instantiate<Opening>();
            next._english = _english;
            var tree = GetTree();
            var parent = GetParent();
            bool current = tree.CurrentScene == this;
            parent.RemoveChild(this);
            parent.AddChild(next);
            if (current) tree.CurrentScene = next;
            QueueFree();
            if (state != null) next.ResumeGame(state, memory);
        }).CallDeferred();
    }

    private void ResumeGame(GameState state, NpcMemory memory)
    {
        _team.Clear();
        _team.AddRange(state.Players.Select(p => p.Id));
        _dialogues.RestoreGame(memory);
        _entrance.Restore(state.Yard);
        _stage = OpeningStage.Briefing;
        EnterFirstRoom();
        FinishBriefing();
        for (int i = 0; i < PartySize; i++)
        {
            var p = state.Players[i];
            if (p.Yard) _party[i].Reparent(_yard.GetNode<Node2D>("Party"), false);
            Place(_party[i], p.Yard ? _yard : _fence, new(p.X, p.Y), Orientation.Front);
        }
        Activate(state.Active);
        if (state.EdWaiting)
        {
            SpawnEd(EdDoor);
            _visitPhase = VisitPhase.Waiting;
        }
        _visitTime = state.VisitTime;
        UpdateDepth();
    }
}
