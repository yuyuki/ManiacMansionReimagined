#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ManiacMansionReimagined.Core.Dialogue;

namespace ManiacMansionReimagined.Application;

public sealed record ReplyCandidate(string Id, string Text);
public sealed record ReplyRequest(DialogueContext Context, string Personality, string PlayerMessage,
    DialogueTurn[] History, ReplyCandidate[] Candidates);

public interface INpcReplyModel
{
    Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken);
}

public sealed class ChooseNpcReply(INpcReplyModel model)
{
    // The caller must revalidate state and action preconditions on the game thread before committing.
    public async Task<DialogueOption?> ExecuteAsync(DialogueContext context, string personality,
        string message, NpcMemory memory, IEnumerable<DialogueOption> options,
        IReadOnlySet<string> allowedActions, string fallbackId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var allowed = NarrativeGuard.Allowed(context, options, allowedActions);
        var fallback = NarrativeGuard.Resolve(fallbackId, allowed);
        if (fallback is null || fallback.ActionId is not null || fallback.HintLevel != 0)
            throw new ArgumentException("A permitted, non-action fallback is required.", nameof(fallbackId));
        if (message.Length > 1000 || string.IsNullOrWhiteSpace(message))
            return fallback;
        var request = new ReplyRequest(context, personality, message,
            memory.Recent(context.NpcId, context.PlayerCharacterId),
            allowed.Select(option => new ReplyCandidate(option.Id, option.Text)).ToArray());
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        try
        {
            var id = await model.ChooseAsync(request, timeout.Token).WaitAsync(timeout.Token);
            cancellationToken.ThrowIfCancellationRequested();
            return NarrativeGuard.Resolve(id, allowed) ?? fallback;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return fallback;
        }
        catch (System.Net.Http.HttpRequestException)
        {
            return fallback;
        }
        catch (System.Text.Json.JsonException)
        {
            return fallback;
        }
    }
}
