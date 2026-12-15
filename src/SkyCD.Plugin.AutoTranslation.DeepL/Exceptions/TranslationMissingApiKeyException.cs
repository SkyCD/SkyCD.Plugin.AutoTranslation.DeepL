namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal sealed class TranslationMissingApiKeyException(string provider)
    : TranslationRequestException($"enter an API key for {provider} in Options → Translations");
