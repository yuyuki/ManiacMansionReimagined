#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ManiacMansionReimagined.Core.Dialogue;

namespace ManiacMansionReimagined.Application;

public sealed record ReplyCandidate(string Id, string Text, string[]? Variants = null);
public sealed record ProposedReply(string Id, string Text);

public interface IRephraseModel : INpcReplyModel
{
    Task<ProposedReply?> ProposeAsync(ReplyRequest request, CancellationToken token);
}
public sealed record ReplyRequest(DialogueContext Context, string Personality, string PlayerMessage,
    DialogueTurn[] History, ReplyCandidate[] Candidates, Relationship? Relation = null, string[]? Prefixes = null, Dictionary<string, string>? Knowledge = null, string? IntentPrompt = null);

public interface INpcReplyModel
{
    Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken);
}

public sealed class ChooseNpcReply(INpcReplyModel model)
{
    public async Task<DialogueOption?> ForEdAsync(DialogueContext context, string message, NpcMemory memory,
        EdProfile ed, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var fallback = new DialogueOption("fallback", ed.Line("fallback"));
        if (message.Length > 1000 || string.IsNullOrWhiteSpace(message)) return fallback;
        var options = ed.FreeOptions(context, memory);
        var last = memory.Recent(EdProfile.Id, context.PlayerCharacterId, 1);
        var classification = new ReplyRequest(context, "", message, last,
            options.Select(o => new ReplyCandidate(o.Intent!, ed.Meaning(o.Intent!))).ToArray(),
            IntentPrompt: ed.IntentPrompt);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        try
        {
            var intent = await model.ChooseAsync(classification, timeout.Token).WaitAsync(timeout.Token);
            token.ThrowIfCancellationRequested();
            if (intent == null) return fallback;
            var selected = options.SingleOrDefault(o => o.Intent == intent)
                ?? options.Single(o => o.Intent == "unknown");
            var forms = ed.Variants(selected.Id);
            if (forms.Length == 0 || selected.RequiredFact != null || model is not IRephraseModel generator)
                return selected;

            var relation = memory.Relation(context.NpcId, context.PlayerCharacterId);
            var history = memory.Recent(context.NpcId, context.PlayerCharacterId)
                .Where(turn => ed.CanRecall(turn.ReplyId, context))
                .Select(turn => turn with { Wording = null }).ToArray();
            var wording = new ReplyRequest(context, ed.Personality, message, history,
                [new(selected.Id, selected.Text, forms)], relation, ed.Prefixes, ed.Knowledge(context, relation));
            var proposal = await generator.ProposeAsync(wording, timeout.Token).WaitAsync(timeout.Token);
            token.ThrowIfCancellationRequested();
            if (proposal == null) return fallback;
            return proposal.Id == selected.Id &&
                NarrativeGuard.IsParaphrase(proposal.Text, selected.Text, forms, ed.Prefixes)
                ? selected with { Text = proposal.Text } : selected;
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested) { return fallback; }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or System.IO.IOException or System.Text.Json.JsonException)
        {
            token.ThrowIfCancellationRequested();
            return fallback;
        }
    }

    // The caller must revalidate state and action preconditions on the game thread before committing.
    public async Task<DialogueOption?> ExecuteAsync(DialogueContext context, string personality,
        string message, NpcMemory memory, IEnumerable<DialogueOption> options,
        IReadOnlySet<string> allowedActions, string fallbackId, CancellationToken cancellationToken,
        Func<string, string[]>? variants = null, string[]? prefixes = null)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var allowed = NarrativeGuard.Allowed(context, options, allowedActions);
        var fallback = NarrativeGuard.Resolve(fallbackId, allowed);
        if (fallback is null || fallback.ActionId is not null || fallback.HintLevel != 0)
            throw new ArgumentException("A permitted, non-action fallback is required.", nameof(fallbackId));
        if (message.Length > 1000 || string.IsNullOrWhiteSpace(message))
            return fallback;
        var request = new ReplyRequest(context, personality, message,
            memory.Recent(context.NpcId, context.PlayerCharacterId)
                .Where(turn => allowed.Any(o => o.Id == turn.ReplyId))
                .Select(turn => turn with { Wording = null }).ToArray(),
            allowed.Select(option => new ReplyCandidate(option.Id, option.Text, variants?.Invoke(option.Id))).ToArray(),
            memory.Relation(context.NpcId, context.PlayerCharacterId), prefixes);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        try
        {
            if (variants != null && model is IRephraseModel generator)
            {
                var proposal = await generator.ProposeAsync(request, timeout.Token).WaitAsync(timeout.Token);
                cancellationToken.ThrowIfCancellationRequested();
                if (proposal == null) return fallback;
                if (NarrativeGuard.Resolve(proposal.Id, allowed) is not { } selected)
                    return fallback;
                if (proposal.Text is not { Length: > 0 and <= 240 } text || selected.ActionId != null || selected.HintLevel != 0 || selected.RequiredFact != null)
                    return selected;
                // A valid intent with unsafe wording keeps its authored classic line.
                return NarrativeGuard.IsParaphrase(text, selected.Text, variants(selected.Id), prefixes ?? [])
                    ? selected with { Text = text } : selected;
            }
            var id = await model.ChooseAsync(request, timeout.Token).WaitAsync(timeout.Token);
            cancellationToken.ThrowIfCancellationRequested();
            return NarrativeGuard.Resolve(id, allowed) ?? fallback;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return fallback;
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or System.IO.IOException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return fallback;
        }
        catch (System.Text.Json.JsonException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return fallback;
        }
    }
}
