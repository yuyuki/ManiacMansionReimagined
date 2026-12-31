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
    private Label _notice = null!;
    private Timer _noticeTimer = null!;

    private bool CanSave => _pursuer == null && _kitchenEd == null && _stage == OpeningStage.Room && !_exiting && !_playing
        && _visitPhase is VisitPhase.Home or VisitPhase.Waiting;

    private void SetupMenu()
    {
        _menu = new ColorRect
        {
            Name = "Menu", Color = new Color("070b2099"), Size = Size, Visible = false, ZIndex = 105
        };
        AddChild(_menu);
        _menu.GuiInput += input =>
        {
            if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                _menu.AcceptEvent();
                _dialoguePanel?.ClosePanel();
            }
        };
        _menu.VisibilityChanged += () =>
        {
            if (_stage != OpeningStage.Room) return;
			_dungeon.ProcessMode = _hall.ProcessMode = _yard.ProcessMode = _fence.ProcessMode = _kitchen.ProcessMode =
				_library.ProcessMode = _lounge.ProcessMode = _basement.ProcessMode = _menu.Visible ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
        };

        _notice = Caption(this, 24, 28);
        _notice.Name = "GameNotice";
        _notice.ZIndex = 120;
        _notice.Hide();
        _noticeTimer = new Timer { OneShot = true, WaitTime = 3 };
        AddChild(_noticeTimer);
        _noticeTimer.Timeout += _notice.Hide;
    }

    private void NotifyGame(string message, bool error = false)
    {
        _notice.Text = TextFor(message);
        _notice.Modulate = new Color(error ? "ffb992" : "63efde");
        _notice.Show();
        _noticeTimer.Start();
    }

    private void ShowOptions()
    {
        if (_stage == OpeningStage.Room)
        {
            _modal.Hide();
            _hover.Hide();
            _touchConsumed = true;
        }
        _menu.Show();
        _menu.MoveToFront();
        var panel = OpenPanel(options: true)!;
        panel.Closed += _menu.Hide;
        panel.Options(_dialogues, () => ReplaceGame(null, new()), ListSaves, LoadGame, DeleteSave, SaveGame, CanSave, QuitGame);
#if DEBUG
        if (OS.IsDebugBuild())
        {
            var toggle = new CheckButton { Name = "TestMode", Text = TextFor("test.mode"), ButtonPressed = _testMode };
            toggle.Toggled += enabled => _testMode = enabled;
            panel.OptionTabs.AddChild(toggle);
        }
#endif
    }

    private bool HandleGameShortcut(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Keycode: Key.F5 or Key.F6 } key
            || _stage is not (OpeningStage.Room or OpeningStage.Selection)
            || (_dialoguePanel != null && !_menu.Visible)) return false;

        GetViewport().SetInputAsHandled();
        if (!key.Echo)
        {
            if (key.Keycode == Key.F5) SaveGame();
            else if (SaveFiles() is { } files)
            {
                if (files.Length == 0) NotifyGame("menu.empty", error: true);
                else LoadGame(files[0].FullName);
            }
        }
        return true;
    }

    private void QuitGame()
    {
        GetNode<AudioStreamPlayer>("Exterior").Stop();
        GetTree().Quit();
    }

	private sealed record PlayerState(string Id, bool Yard, float X, float Y, Orientation Facing = Orientation.Front,
		bool Hall = false, bool Kitchen = false, bool Dungeon = false, bool Lounge = false, bool Basement = false, bool Library = false);
    private sealed record GameState(int Version, PlayerState[] Players, int Active, YardEntrance.State Yard,
        MemoryEntry[] Conversations, bool EdWaiting, double VisitTime, bool SignWarning = false, HallState? Hall = null,
		KitchenState.State? Kitchen = null, double? EdnaSeconds = null, LoungeState.State? Lounge = null,
		PrisonState.State? Prison = null);

    private const string SavePrefix = "opening-save-";
    private static string SaveDirectory => ProjectSettings.GlobalizePath("user://");

    private FileInfo[]? SaveFiles()
    {
        try
        {
            return new DirectoryInfo(SaveDirectory).EnumerateFiles("opening-save*.json")
                .Where(file => file.Name == "opening-save.json" ||
                    (file.Name.StartsWith(SavePrefix, StringComparison.Ordinal)
                     && Guid.TryParseExact(Path.GetFileNameWithoutExtension(file.Name)[SavePrefix.Length..], "N", out _)))
                .OrderByDescending(file => file.LastWriteTimeUtc).ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NotifyGame("menu.error", error: true);
            return null;
        }
    }

    private Dialogue.SaveEntry[]? ListSaves()
    {
        return SaveFiles()?.Select(file =>
        {
            var label = file.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");
            var tooltip = file.FullName;
            try
            {
                var state = ReadSave(file.FullName);
                var player = state.Players[state.Active];
                label += "   ·   " + TextFor(player.Id);
                tooltip = TextFor(player.Hall ? "yard.hall" : player.Yard ? "exit" : "yard.back") + "\n" + tooltip;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // Keep unreadable saves available for deletion.
                tooltip = TextFor("menu.error") + "\n" + tooltip;
            }
            return new Dialogue.SaveEntry(file.FullName, label, tooltip);
        }).ToArray();
    }

    private void DeleteSave(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NotifyGame("menu.error", error: true);
        }
    }

    private void SaveGame()
    {
        if (!CanSave)
        {
            NotifyGame("menu.busy", error: true);
            return;
        }
		var players = _party.Select((actor, i) => new PlayerState(_team[i], _yard.IsAncestorOf(actor),
			actor.Position.X, actor.Position.Y, actor.Facing, _hall.IsAncestorOf(actor), _kitchen.IsAncestorOf(actor),
			_dungeon.IsAncestorOf(actor), _lounge.IsAncestorOf(actor), _basement.IsAncestorOf(actor), _library.IsAncestorOf(actor))).ToArray();
        var state = new GameState(1, players, _active, _entrance.Snapshot(), _dialogues.Memory.Snapshot(),
			_visitPhase == VisitPhase.Waiting, _visitTime, _signWarning, _hallState, _kitchenState.Snapshot(), _ednaSeconds,
			_loungeState.Snapshot(), _prisonState.Snapshot());
        try
        {
            var path = Path.Combine(SaveDirectory, $"{SavePrefix}{Guid.NewGuid():N}.json");
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(state));
            File.Move(path + ".tmp", path);
            NotifyGame("menu.saved");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            NotifyGame("menu.error", error: true);
        }
    }

    private static GameState ReadSave(string path)
    {
        var state = JsonSerializer.Deserialize<GameState>(File.ReadAllText(path));
        if (state is not { Version: 1, Players.Length: PartySize, Active: >= 0 and < PartySize,
            Yard.Mail: not null, Yard.Strong: not null, Conversations: not null }
            || state.Players.Any(p => p == null || !Cast.Contains(p.Id) || !Enum.IsDefined(p.Facing))
            || state.EdnaSeconds is < 0 or > 300
			|| state.Players.Any(p => (p.Dungeon ? 1 : 0) + (p.Yard ? 1 : 0) + (p.Hall ? 1 : 0)
				+ (p.Kitchen ? 1 : 0) + (p.Library ? 1 : 0) + (p.Lounge ? 1 : 0) + (p.Basement ? 1 : 0) > 1)
            || state.Hall?.Holder is int holder && (holder < 0 || holder >= PartySize || !state.Players[holder].Hall)
            || state.Players[0].Id != Cast[0] || state.Players.Select(p => p.Id).Distinct().Count() != PartySize)
            throw new JsonException();
        return state;
    }

    private void LoadGame(string path)
    {
        try
        {
            var state = ReadSave(path);
			if (state.Players.Any(p => !GetNode<Rooms.RoomView>(p.Library ? "Library" : p.Lounge ? "Lounge" : p.Basement ? "Basement"
				: p.Dungeon ? "Dungeon" : p.Kitchen ? "Kitchen" : p.Hall ? "Hall" : p.Yard ? "Yard" : "Fence")
                .Projection().TryMapClick(p.X, p.Y, out _, out _)))
                throw new JsonException();
            ReplaceGame(state, NpcMemory.Restore(state.Conversations));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            NotifyGame("menu.error", error: true);
        }
    }

    private void ReplaceGame(GameState? state, NpcMemory memory)
    {
        Callable.From(() =>
        {
            var next = GD.Load<PackedScene>(SceneFilePath).Instantiate<Opening>();
            // F6 shortcuts apply only to the initial launch, never to a reload.
            next.StartAt = EntryPoint.Selection;
            next._english = _english;
#if DEBUG
            next._testMode = _testMode;
#endif
            next._settings = _settings;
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
        _hallState = state.Hall ?? new();
        if (state.Kitchen != null) _kitchenState.Restore(state.Kitchen);
		if (state.Lounge != null) _loungeState.Restore(state.Lounge);
		RefreshLounge();
		if (state.Prison != null) _prisonState.Restore(state.Prison);
        _entrance.Restore(state.Yard, state.EdWaiting, state.VisitTime);
        _stage = OpeningStage.Briefing;
        EnterFirstRoom(outdoors: false);
        FinishBriefing();
        for (int i = 0; i < PartySize; i++)
        {
            var p = state.Players[i];
			var room = p.Library ? _library : p.Lounge ? _lounge : p.Basement ? _basement : p.Dungeon ? _dungeon
				: p.Kitchen ? _kitchen : p.Hall ? _hall : p.Yard ? _yard : _fence;
            if (room != _fence) _party[i].Reparent(room.GetNode<Node2D>("Party"), false);
            Place(_party[i], room, new(p.X, p.Y), p.Facing);
        }
        _ednaSeconds = state.EdnaSeconds;
        if (_ednaSeconds is > 0) StartEdna(_ednaSeconds.Value);
		else if (_ednaSeconds == null && state.Players.Any(p => p.Hall || p.Kitchen || p.Dungeon || p.Library || p.Lounge || p.Basement))
            _ednaSeconds = 0; // Older saves already inside the mansion.
        Activate(state.Active);
        if (_hallState.Holder is int holder) HoldStatue(holder);
        if (state.EdWaiting)
        {
            SpawnEd(EdDoor);
            _visitPhase = VisitPhase.Waiting;
        }
        _visitTime = state.VisitTime;
        _signWarning = state.SignWarning;
        UpdateDepth();
        NotifyGame("menu.loaded");
    }
}
