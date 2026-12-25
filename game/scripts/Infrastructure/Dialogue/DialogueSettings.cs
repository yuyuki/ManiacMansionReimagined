#nullable enable
using System;
using System.Net.Http;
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

    public static HttpClient CreateClient() => new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseProxy = false
    });

    private sealed class ClassicReplyModel : INpcReplyModel
    {
        public Task<string?> ChooseAsync(ReplyRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<string?>(null);
        }
    }
}
