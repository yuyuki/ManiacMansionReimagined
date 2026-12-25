#nullable enable
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using ManiacMansionReimagined.Application;

namespace ManiacMansionReimagined.Infrastructure.Dialogue;

public sealed class DialogueSettings
{
    private const string Path = "user://dialogue.cfg";
    public bool UseAi { get; set; }
    public string Endpoint { get; set; } = "http://127.0.0.1:1234/v1/chat/completions";
    public string Model { get; set; } = "";
    // Session-only credential; never persisted in plaintext.
    public string ApiKey { get; set; } = "";
    public bool AiAvailable => OS.HasFeature("windows");
    public bool EffectiveAi => AiAvailable && UseAi;

    public static DialogueSettings Load()
    {
        var settings = new DialogueSettings();
        var config = new ConfigFile();
        if (config.Load(Path) != Error.Ok) return settings;
        settings.UseAi = config.GetValue("dialogue", "ai", false).AsBool();
        settings.Endpoint = config.GetValue("dialogue", "endpoint", settings.Endpoint).AsString();
        settings.Model = config.GetValue("dialogue", "model", "").AsString();
        return settings;
    }

    public Error Save()
    {
        var config = new ConfigFile();
        config.SetValue("dialogue", "ai", UseAi);
        config.SetValue("dialogue", "endpoint", Endpoint);
        config.SetValue("dialogue", "model", Model);
        return config.Save(Path);
    }

    public bool TryEndpoint(out Uri? uri) =>
        Uri.TryCreate(Endpoint, UriKind.Absolute, out uri) && uri.IsLoopback
        && uri.Scheme == Uri.UriSchemeHttp && uri.UserInfo.Length == 0
        && uri.AbsolutePath.EndsWith("/chat/completions", StringComparison.Ordinal);

    public INpcReplyModel CreateModel(HttpClient client, string prompt) =>
        EffectiveAi && TryEndpoint(out var uri) && !string.IsNullOrWhiteSpace(Model)
            ? new LocalNpcReplyModel(client, uri!, Model, prompt) : new ClassicReplyModel();

    public HttpClient CreateClient()
    {
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false });
        if (!string.IsNullOrWhiteSpace(ApiKey))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);
        return client;
    }

    public async Task<bool> TestAsync(CancellationToken cancellationToken)
    {
        if (!AiAvailable || !TryEndpoint(out var uri) || string.IsNullOrWhiteSpace(Model)) return false;
        using var client = CreateClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            var models = new Uri(uri!, "models");
            using var response = await client.GetAsync(models, timeout.Token);
            if (!response.IsSuccessStatusCode) return false;
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array) return false;
            foreach (var item in data.EnumerateArray())
                if (item.TryGetProperty("id", out var id) && id.GetString() == Model) return true;
            return false;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or OperationCanceledException or InvalidOperationException or FormatException)
        { return false; }
    }

    private sealed class ClassicReplyModel : INpcReplyModel
    {
        public Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<string?>(null);
        }
    }
}
