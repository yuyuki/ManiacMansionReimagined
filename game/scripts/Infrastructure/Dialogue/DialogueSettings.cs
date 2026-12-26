#nullable enable
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using HttpClient = System.Net.Http.HttpClient;
using ManiacMansionReimagined.Application;

namespace ManiacMansionReimagined.Infrastructure.Dialogue;

public sealed class DialogueSettings
{
    private const string Path = "user://dialogue.cfg";
    public bool UseAi { get; set; }
    public string? PreferredModel { get; set; }
    public string Endpoint { get; set; } = "http://127.0.0.1:1234/v1/chat/completions";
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
        return settings;
    }

    public Error Save()
    {
        var config = new ConfigFile();
        config.SetValue("dialogue", "ai", UseAi);
        config.SetValue("dialogue", "endpoint", Endpoint);
        return config.Save(Path);
    }

    public bool TryEndpoint(out Uri? uri) =>
        Uri.TryCreate(Endpoint, UriKind.Absolute, out uri) && LocalNpcReplyModel.IsLocal(uri);

    public bool Valid => TryEndpoint(out _)
        && System.Linq.Enumerable.All(ApiKey, c => c is >= '!' and <= '~');

    public INpcReplyModel CreateModel(HttpClient client, string prompt) =>
        EffectiveAi && Valid && TryEndpoint(out var uri)
            ? new LocalNpcReplyModel(client, uri!, prompt, PreferredModel) : new ClassicReplyModel();

    public HttpClient CreateClient()
    {
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false, UseCookies = false })
        { MaxResponseContentBufferSize = 256 * 1024 };
        if (AiAvailable && Valid && ApiKey.Length > 0)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);
        return client;
    }

    public async Task<string[]?> TestAsync(CancellationToken cancellationToken)
    {
        if (!AiAvailable || !Valid || !TryEndpoint(out var uri)) return null;
        using var client = CreateClient();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            var adapter = new LocalNpcReplyModel(client, uri!, "");
            return await adapter.LoadedModelsAsync(timeout.Token);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or OperationCanceledException or InvalidOperationException or FormatException)
        { return null; }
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
