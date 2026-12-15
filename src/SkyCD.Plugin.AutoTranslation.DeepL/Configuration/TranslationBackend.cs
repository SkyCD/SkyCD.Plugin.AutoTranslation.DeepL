using System;
using System.Collections.Generic;
using System.Linq;
using IconPacks.Avalonia.Lucide;

namespace SkyCD.Plugin.AutoTranslation.DeepL.Configuration;

internal sealed record TranslationBackend(string Id, string Name, PackIconLucideKind Icon, string Setup,
    string? ApiKeySetting = null, string? SetupKey = null, string? SetupUrl = null, string? SetupLinkKey = null,
    string? Brand = null)
{
    public const string Setting = "backend";

    public static IReadOnlyList<TranslationBackend> All { get; } =
    [
        new("deepl-free", "DeepL API Free", PackIconLucideKind.Languages, "", "deepl-free.apiKey",
            TranslationSettingsText.DeepLFreeSetup, "https://www.deepl.com/en/your-account/keys",
            TranslationSettingsText.DeepLSetupLink, Brand: "deepl"),
        new("deepl-pro", "DeepL API Pro", PackIconLucideKind.Languages, "", "deepl-pro.apiKey",
            TranslationSettingsText.DeepLProSetup, "https://www.deepl.com/en/your-account/keys",
            TranslationSettingsText.DeepLSetupLink, Brand: "deepl")
    ];

    public static TranslationBackend FromSettings(IReadOnlyDictionary<string, string?> settings) =>
        All.FirstOrDefault(backend => backend.Id == settings.GetValueOrDefault(Setting)) ?? All[0];
}
