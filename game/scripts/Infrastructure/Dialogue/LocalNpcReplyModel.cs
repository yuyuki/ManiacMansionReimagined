#nullable enable
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ManiacMansionReimagined.Application;

namespace ManiacMansionReimagined.Infrastructure.Dialogue;

// OpenAI-compatible local endpoint (LM Studio or llama-server). No remote fallback.
public sealed class LocalNpcReplyModel : INpcReplyModel
{
    private readonly HttpClient _client;
    private readonly Uri _endpoint;
    private readonly string _model;
    private readonly string _systemPrompt;

    public LocalNpcReplyModel(HttpClient client, Uri endpoint, string model, string systemPrompt)
    {
        if (!endpoint.IsLoopback || endpoint.Scheme != Uri.UriSchemeHttp)
            throw new ArgumentException("A loopback HTTP endpoint is required.", nameof(endpoint));
        _client = client;
        _endpoint = endpoint;
        _model = model;
        _systemPrompt = systemPrompt;
    }

    public async Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken)
    {
        using var response = await _client.PostAsJsonAsync(_endpoint, new
        {
            model = _model,
            temperature = 0.2,
            max_tokens = 48,
            messages = new[]
            {
                new { role = "system", content = _systemPrompt },
                new { role = "user", content = JsonSerializer.Serialize(request) }
            }
        }, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        if (!document.RootElement.TryGetProperty("choices", out var choices)
            || choices.ValueKind != JsonValueKind.Array || choices.GetArrayLength() == 0
            || !choices[0].TryGetProperty("message", out var message)
            || !message.TryGetProperty("content", out var content)
            || content.ValueKind != JsonValueKind.String)
            return null;
        return content.GetString()?.Trim();
    }
}
