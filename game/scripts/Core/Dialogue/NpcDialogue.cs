#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Dialogue;

public sealed record DialogueOption(string Id, string Text, int HintLevel = 0, string? RequiredFact = null, string? ActionId = null);
public sealed record DialogueTurn(string PlayerMessage, string ReplyId);
public sealed record DialogueContext(string Language, string NpcId, string PlayerCharacterId,
    string RoomId, string PlotStage, IReadOnlyList<string> Inventory,
    IReadOnlyList<string> RevealedFacts, int AllowedHintLevel, long Revision);

public static class NarrativeGuard
{
    public static DialogueOption[] Allowed(DialogueContext context, IEnumerable<DialogueOption> options,
        IReadOnlySet<string> allowedActions) =>
        options.Where(option => option.HintLevel >= 0 && option.HintLevel <= context.AllowedHintLevel
            && (option.RequiredFact is null || context.RevealedFacts.Contains(option.RequiredFact))
            && (option.ActionId is null || allowedActions.Contains(option.ActionId))).ToArray();

    public static DialogueOption? Resolve(string? id, IEnumerable<DialogueOption> allowed) =>
        allowed.SingleOrDefault(option => string.Equals(option.Id, id, StringComparison.Ordinal));
}

// One instance per save slot. Only accepted turns are recorded.
public sealed class NpcMemory
{
    private readonly Dictionary<(string Npc, string Player), List<DialogueTurn>> _history = new();

    public void Record(string npc, string player, DialogueTurn turn)
    {
        if (!_history.TryGetValue((npc, player), out var turns))
            _history[(npc, player)] = turns = new();
        turns.Add(turn);
    }

    public DialogueTurn[] Recent(string npc, string player, int limit = 12) =>
        _history.TryGetValue((npc, player), out var turns)
            ? turns.TakeLast(Math.Max(0, limit)).ToArray() : Array.Empty<DialogueTurn>();

    public MemoryEntry[] Snapshot() => _history.Select(pair =>
        new MemoryEntry(pair.Key.Npc, pair.Key.Player, pair.Value.ToArray())).ToArray();

    public static NpcMemory Restore(IEnumerable<MemoryEntry> entries)
    {
        var memory = new NpcMemory();
        foreach (var entry in entries)
            foreach (var turn in entry.Turns)
                memory.Record(entry.NpcId, entry.PlayerId, turn);
        return memory;
    }
}

public sealed record MemoryEntry(string NpcId, string PlayerId, DialogueTurn[] Turns);
