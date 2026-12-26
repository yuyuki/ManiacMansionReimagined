#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace ManiacMansionReimagined.Core.Dialogue;

// The profile owns narrative data. Only the game can supply facts or apply consequences.
public sealed class EdProfile
{
    public const string Id = "weird_ed";
    private sealed record Wording(string Fr, string En);
    private sealed record Terms(string[] Fr, string[] En);
    private sealed record LineData(string Fr, string En, string? Topic, string? Pending,
        string? Requires, string? Relation, Terms? Variants, bool Known = false);
    private sealed record Rule(string Intent, string[] Replies, string? Topic, string? Pending, string? Relation);
    private sealed record Departure(string Choice, int MinimumSuspicion, string Reply);
    private sealed record PrivateFact(string Fr, string En, Wording Boundary);
    private sealed record Profile(Wording Personality, Wording Prompt, Wording IntentPrompt, Terms Prefixes, Departure Dismissal,
        Dictionary<string, string[]> Classic, Dictionary<string, Wording> Intents, Rule[] Rules,
        Dictionary<string, LineData> Lines, int ExcludeRecent, Dictionary<string, PrivateFact> PrivateKnowledge);

    private readonly Profile _data;
    private readonly bool _english;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public EdProfile(string json, string language)
    {
        _english = language == "en";
        _data = JsonSerializer.Deserialize<Profile>(json, JsonOptions) ?? throw new JsonException("Missing profile");
        if (_data is not { Intents.Count: > 0, Rules.Length: > 0, Lines.Count: > 0, Classic.Count: > 0,
            Dismissal: not null, Personality: not null, Prompt: not null, IntentPrompt: not null, Prefixes: not null, PrivateKnowledge: not null })
            throw new JsonException("Incomplete dialogue profile");
        var topics = _data.Lines.Values.Select(l => l.Topic).ToHashSet();
        var questions = _data.Lines.Values.Select(l => l.Pending).ToHashSet();
        if (!_data.Lines.ContainsKey("fallback") || !_data.Lines.ContainsKey("choice.goodbye") || _data.ExcludeRecent < 1 ||
            _data.Intents.Values.Any(i => string.IsNullOrWhiteSpace(i.Fr) || string.IsNullOrWhiteSpace(i.En)) ||
            _data.Rules.Any(r => !topics.Contains(r.Topic) || !questions.Contains(r.Pending)) || _data.Rules.Last().Intent != "unknown" ||
            _data.Rules.Last().Replies.Distinct().Count() <= _data.ExcludeRecent ||
            _data.Rules.Any(r => !_data.Intents.ContainsKey(r.Intent) || !r.Replies.All(_data.Lines.ContainsKey)) ||
            _data.Classic.Any(c => !_data.Lines.ContainsKey("choice." + c.Key) || !c.Value.All(_data.Lines.ContainsKey)) ||
            !_data.Lines.ContainsKey(_data.Dismissal.Reply) ||
            _data.Lines.Values.Any(l => string.IsNullOrWhiteSpace(l.Fr) || string.IsNullOrWhiteSpace(l.En)))
            throw new JsonException("Invalid dialogue profile, translation or reference");
    }

    private string[] Local(Terms terms) => _english ? terms.En : terms.Fr;
    public string Personality => _english ? _data.Personality.En : _data.Personality.Fr;
    public string IntentPrompt => _english ? _data.IntentPrompt.En : _data.IntentPrompt.Fr;
    public string Prompt => _english ? _data.Prompt.En : _data.Prompt.Fr;
    public string[] Prefixes => Local(_data.Prefixes);
    public string Farewell => _data.Dismissal.Reply;
    public string Line(string id)
    {
        var line = _data.Lines.GetValueOrDefault(id) ?? _data.Lines["fallback"];
        return _english ? line.En : line.Fr;
    }
    public string[] Variants(string id) => _data.Lines[id].Variants is { } variants ? Local(variants) : [];

    private static bool Fits(string? condition, Relationship r) => condition switch
    {
        null => true,
        "trusted" => r.Trust > r.Suspicion,
        "notHostile" => r.Trust >= r.Suspicion,
        "notTrusted" => r.Trust <= r.Suspicion,
        _ => false
    };

    private bool Available(string id, DialogueContext context, Relationship relation) =>
        _data.Lines.TryGetValue(id, out var line) && Fits(line.Relation, relation) &&
        (line.Requires == null || context.RevealedFacts.Contains(line.Requires));

    public Dictionary<string, string> Knowledge(DialogueContext ctx, Relationship relation)
    {
        var knowledge = _data.Lines.Where(p => p.Value.Known && Available(p.Key, ctx, relation))
            .ToDictionary(p => p.Key, p => Line(p.Key));
        // Only disclosure boundaries are sent to the model, never the underlying puzzle facts.
        foreach (var (id, fact) in _data.PrivateKnowledge)
            knowledge.Add("boundary." + id, _english ? fact.Boundary.En : fact.Boundary.Fr);
        return knowledge;
    }

    public bool CanRecall(string id, DialogueContext ctx) => _data.Lines.TryGetValue(id, out var line)
        && (line.Requires == null || ctx.RevealedFacts.Contains(line.Requires));

    private DialogueOption Reply(string id)
    {
        var line = _data.Lines[id];
        return new(id, Line(id), RequiredFact: line.Requires, Topic: line.Topic, Pending: line.Pending);
    }

    public DialogueOption[] Options(DialogueContext context, Relationship relation) =>
        _data.Classic.Values.SelectMany(ids => ids).Prepend("fallback").Distinct()
            .Where(id => Available(id, context, relation)).Select(Reply).ToArray();

    public Dictionary<string, DialogueOption> Choices(DialogueContext context, NpcMemory memory)
    {
        var options = Options(context, memory.Relation(Id, context.PlayerCharacterId));
        var choices = new Dictionary<string, DialogueOption>();
        foreach (var (id, replies) in _data.Classic)
        {
            if (memory.HasUsedChoice(Id, context.PlayerCharacterId, id)) continue;
            var reply = replies.Select(key => NarrativeGuard.Resolve(key, options)).FirstOrDefault(o => o != null);
            if (reply != null) choices.Add(id, reply);
        }
        return choices;
    }

    public string Meaning(string intent)
    {
        var meaning = _data.Intents[intent];
        return _english ? meaning.En : meaning.Fr;
    }

    public string? SocialChoice(string? intent) => intent is "polite" or "prank" ? intent : null;

    public bool EndsVisit(DialogueTurn turn, Relationship relation) =>
        turn.Choice == _data.Dismissal.Choice && relation.Suspicion >= _data.Dismissal.MinimumSuspicion
        && relation.Suspicion > relation.Trust;

    // Build the allowed route for each meaning. The model alone interprets the player's words.
    public DialogueOption[] FreeOptions(DialogueContext context, NpcMemory memory)
    {
        var recent = memory.Recent(Id, context.PlayerCharacterId, _data.ExcludeRecent);
        var previous = recent.LastOrDefault();
        var topic = context.SignWarning ? "sign" : previous?.Topic;
        if (topic == null && previous != null && _data.Lines.TryGetValue(previous.ReplyId, out var saved))
            topic = saved.Topic;
        var relation = memory.Relation(Id, context.PlayerCharacterId);
        var routes = new Dictionary<string, DialogueOption>();
        foreach (var rule in _data.Rules)
        {
            if (routes.ContainsKey(rule.Intent) || rule.Topic != null && rule.Topic != topic
                || rule.Pending != null && rule.Pending != previous?.Pending || !Fits(rule.Relation, relation)) continue;
            var id = rule.Replies.FirstOrDefault(id => Available(id, context, relation)
                && !recent.Any(turn => turn.ReplyId == id));
            if (id != null) routes[rule.Intent] = Reply(id) with { Intent = rule.Intent };
        }
        // Keep short replies classifiable even when no question is pending.
        return _data.Intents.Keys.Select(intent => routes.TryGetValue(intent, out var option)
            ? option : routes["unknown"] with { Intent = intent }).ToArray();
    }
}
