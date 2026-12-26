#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace ManiacMansionReimagined.Core.Dialogue;

public sealed record DialogueOption(string Id, string Text, int HintLevel = 0, string? RequiredFact = null, string? ActionId = null,
    string? Topic = null, string? Pending = null, string? Intent = null);
public sealed record DialogueTurn(string PlayerMessage, string ReplyId, string? Choice = null,
    string? Wording = null, string? Language = null, string? Topic = null, string? Pending = null,
    bool? Classic = null)
{
    // Older slots only distinguished typed social choices by their topic.
    public bool IsClassic() => Choice != null && (Classic ?? Topic == null);

    public static DialogueTurn Accepted(string message, DialogueOption reply, string language, string? choice = null) =>
        new(message, reply.Id, choice, reply.Text, language, reply.Topic, reply.Pending);
}
public sealed record Relationship(int Trust, int Suspicion)
{
    public Relationship After(string? choice) => choice switch
    {
        "polite" => this with { Trust = Math.Min(3, Trust + 1) },
        "prank" => this with { Suspicion = Math.Min(3, Suspicion + 1) },
        _ => this
    };
}
public sealed record DialogueContext(string Language, string NpcId, string PlayerCharacterId,
    string RoomId, string PlotStage, IReadOnlyList<string> Inventory,
    IReadOnlyList<string> RevealedFacts, int AllowedHintLevel, long Revision, bool SignWarning = false);

public static class NarrativeGuard
{
    public static DialogueOption[] Allowed(DialogueContext context, IEnumerable<DialogueOption> options,
        IReadOnlySet<string> allowedActions) =>
        options.Where(option => option.HintLevel >= 0 && option.HintLevel <= context.AllowedHintLevel
            && (option.RequiredFact is null || context.RevealedFacts.Contains(option.RequiredFact))
            && (option.ActionId is null || allowedActions.Contains(option.ActionId))).ToArray();

    // Keep word order, negation and punctuation intact. Only one authored prefix is optional.
    public static bool IsParaphrase(string text, string original, string[] variants, string[] interjections)
    {
        if (variants.Length == 0) return text == original;
        return text.Length is > 0 and <= 240 && variants.Append(original).Any(form =>
            text == form || interjections.Any(prefix => text == prefix + " " + form));
    }

    public static bool IsCurrent(DialogueContext request, DialogueContext current) =>
        request.Revision == current.Revision && request.SignWarning == current.SignWarning && request.Language == current.Language
        && request.PlayerCharacterId == current.PlayerCharacterId && request.NpcId == current.NpcId
        && request.RoomId == current.RoomId && request.PlotStage == current.PlotStage
        && request.AllowedHintLevel == current.AllowedHintLevel
        && request.Inventory.SequenceEqual(current.Inventory)
        && request.RevealedFacts.SequenceEqual(current.RevealedFacts);

    public static DialogueOption? Resolve(string? id, IEnumerable<DialogueOption> allowed) =>
        allowed.SingleOrDefault(option => string.Equals(option.Id, id, StringComparison.Ordinal));
}

// One instance per save slot. Only accepted turns are recorded.
public sealed class NpcMemory
{
    private readonly Dictionary<(string Npc, string Player), Relationship> _relations = new();
    private readonly Dictionary<(string Npc, string Player), List<DialogueTurn>> _history = new();

    public void Record(string npc, string player, DialogueTurn turn)
    {
        if (!_history.TryGetValue((npc, player), out var turns))
            _history[(npc, player)] = turns = new();
        turns.Add(turn);
        _relations[(npc, player)] = Relation(npc, player).After(turn.Choice);
    }

    public DialogueTurn[] Recent(string npc, string player, int limit = 12) =>
        _history.TryGetValue((npc, player), out var turns)
            ? turns.TakeLast(Math.Max(0, limit)).ToArray() : Array.Empty<DialogueTurn>();

    public Relationship Relation(string npc, string player) =>
        _relations.GetValueOrDefault((npc, player), new Relationship(0, 0));

    public bool HasUsedChoice(string npc, string player, string choice) =>
        _history.TryGetValue((npc, player), out var turns) &&
        turns.Any(turn => turn.IsClassic() && turn.Choice == choice);

    public MemoryEntry[] Snapshot() => _history.Select(pair =>
        new MemoryEntry(pair.Key.Npc, pair.Key.Player, pair.Value.ToArray())).ToArray();

    public static NpcMemory Restore(IEnumerable<MemoryEntry> entries)
    {
        var memory = new NpcMemory();
        foreach (var entry in entries)
        {
            if (entry?.Turns == null || string.IsNullOrWhiteSpace(entry.NpcId) || string.IsNullOrWhiteSpace(entry.PlayerId))
                throw new ArgumentException("Invalid conversation.");
            foreach (var turn in entry.Turns)
            {
                if (turn?.PlayerMessage == null || turn.PlayerMessage.Length > 1000 || string.IsNullOrWhiteSpace(turn.ReplyId))
                    throw new ArgumentException("Invalid turn.");
                memory.Record(entry.NpcId, entry.PlayerId, turn);
            }
        }
        return memory;
    }
}

public sealed record MemoryEntry(string NpcId, string PlayerId, DialogueTurn[] Turns);
