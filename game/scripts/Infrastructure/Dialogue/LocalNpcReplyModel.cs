#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ManiacMansionReimagined.Application;

namespace ManiacMansionReimagined.Infrastructure.Dialogue;

// LM Studio discovery and OpenAI-compatible chat on the same local server.
public sealed class LocalNpcReplyModel : IRephraseModel
{
    // Keep accented words readable inside the nested JSON shown to the model.
    private static readonly JsonSerializerOptions PromptJson = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
    };
    private readonly HttpClient _client;
    private readonly Uri _endpoint;
    private readonly string _systemPrompt;

    public static bool IsLocal(Uri uri) =>
        uri.IsAbsoluteUri && uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback
        && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0
        && uri.AbsolutePath.EndsWith("/chat/completions", StringComparison.Ordinal);

    private readonly string? _preferredModel;

    public LocalNpcReplyModel(HttpClient client, Uri endpoint, string systemPrompt, string? preferredModel = null)
    {
        if (!IsLocal(endpoint))
            throw new ArgumentException("A loopback HTTP endpoint is required.", nameof(endpoint));
        _client = client;
        _endpoint = endpoint;
        _systemPrompt = systemPrompt;
        _preferredModel = preferredModel;
    }

    public async Task<string[]> LoadedModelsAsync(CancellationToken token)
    {
        var catalog = new Uri(_endpoint, "/api/v1/models");
        using var response = await _client.GetAsync(catalog, token);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(token));
        if (doc.RootElement.ValueKind != JsonValueKind.Object ||
            !doc.RootElement.TryGetProperty("models", out var models) || models.ValueKind != JsonValueKind.Array)
            throw new JsonException();

        var loaded = new List<string>();
        foreach (var model in models.EnumerateArray())
        {
            if (model.ValueKind != JsonValueKind.Object || !model.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String || !type.ValueEquals("llm")
                || !model.TryGetProperty("loaded_instances", out var instances)
                || instances.ValueKind != JsonValueKind.Array) continue;
            foreach (var instance in instances.EnumerateArray())
            {
                if (instance.ValueKind == JsonValueKind.Object && instance.TryGetProperty("id", out var id)
                    && id.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(id.GetString()))
                    loaded.Add(id.GetString()!);
            }
        }
        return loaded.Distinct(StringComparer.Ordinal).ToArray();
    }

    public async Task<ProposedReply?> ProposeAsync(ReplyRequest request, CancellationToken token)
    {
        var format = new
        {
            type = "json_schema",
            json_schema = new
            {
                name = "npc_reply", strict = true,
                schema = new
                {
                    type = "object", additionalProperties = false,
                    properties = new
                    {
                        id = new { type = "string", @enum = request.Candidates.Select(c => c.Id).ToArray() },
                        text = new { type = "string" }
                    },
                    required = new[] { "id", "text" }
                }
            }
        };
        var raw = await SendAsync(request, token, format);
        // A missing model is a service failure. Invalid generated content is a narrative rejection.
        if (raw == null) return null;
        var rejected = new ProposedReply("", "");
        if (raw.Length is 0 or > 1024) return rejected;
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2
                || !root.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String
                || !root.TryGetProperty("text", out var text) || text.ValueKind != JsonValueKind.String)
                return rejected;
            return new(id.GetString()!, text.GetString()!);
        }
        catch (JsonException) { return rejected; }
    }

    public async Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken)
    {
        if (request.IntentPrompt == null) return await SendAsync(request, cancellationToken, null);
        var format = new
        {
            type = "json_schema",
            json_schema = new
            {
                name = "npc_intent", strict = true,
                schema = new
                {
                    type = "object", additionalProperties = false,
                    properties = new { intent = new { type = "string", @enum = request.Candidates.Select(c => c.Id).ToArray() } },
                    required = new[] { "intent" }
                }
            }
        };
        var raw = await SendAsync(request, cancellationToken, format);
        if (raw == null) return null;
        if (raw.Length is 0 or > 256) return "";
        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            return root.ValueKind == JsonValueKind.Object && root.EnumerateObject().Count() == 1
                && root.TryGetProperty("intent", out var intent) && intent.ValueKind == JsonValueKind.String
                ? intent.GetString() : "";
        }
        catch (JsonException) { return ""; }
    }

    private async Task<string?> SendAsync(ReplyRequest request, CancellationToken cancellationToken, object? format)
    {
        var models = await LoadedModelsAsync(cancellationToken);
        if (models.Length == 0) return null;
        var model = models.FirstOrDefault(id => id == _preferredModel) ?? models[0];
        var system = request.IntentPrompt == null ? _systemPrompt : request.IntentPrompt + "\n" +
            JsonSerializer.Serialize(request.Candidates.ToDictionary(c => c.Id, c => c.Text), PromptJson);
        var last = request.History.LastOrDefault();
        var payload = request.IntentPrompt == null ? JsonSerializer.Serialize(request, PromptJson) : JsonSerializer.Serialize(new
        {
            PreviousTopic = request.Context.SignWarning ? "sign" : last?.Topic,
            PendingQuestion = last?.Pending,
            request.PlayerMessage
        }, PromptJson);
        using var response = await _client.PostAsJsonAsync(_endpoint, new
        {
            model,
            response_format = format,
            temperature = 0.0,
            max_tokens = 120,
            messages = new[]
            {
                new { role = "system", content = system },
                new { role = "user", content = payload }
            }
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (document.RootElement.ValueKind != JsonValueKind.Object
            || !document.RootElement.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array || choices.GetArrayLength() == 0
            || choices[0].ValueKind != JsonValueKind.Object
            || !choices[0].TryGetProperty("message", out var message)
            || message.ValueKind != JsonValueKind.Object
            || !message.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.String)
            return null;
        return content.GetString()?.Trim();
    }
}
