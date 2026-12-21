using System.Collections.Generic;
using System.Text.Json.Serialization;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.Plugin.AutoTranslation.DeepL.Models;

internal sealed record TranslationSettings : IModel<string>
{
    public string Id => "settings";
    public string Backend { get; init; } = "deepl-free";
    [JsonPropertyName("deepl-free.apiKey")]
    public string? FreeApiKey { get; init; }
    [JsonPropertyName("deepl-pro.apiKey")]
    public string? ProApiKey { get; init; }

    public IReadOnlyDictionary<string, string?> ToDictionary() => new Dictionary<string, string?>
    {
        ["backend"] = Backend,
        ["deepl-free.apiKey"] = FreeApiKey,
        ["deepl-pro.apiKey"] = ProApiKey,
    };

    public static TranslationSettings From(IReadOnlyDictionary<string, string?> settings) => new()
    {
        Backend = settings.GetValueOrDefault("backend") ?? "deepl-free",
        FreeApiKey = settings.GetValueOrDefault("deepl-free.apiKey"),
        ProApiKey = settings.GetValueOrDefault("deepl-pro.apiKey"),
    };
}
