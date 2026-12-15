namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal sealed class TranslationValueSizeLimitException(string backendName)
    : TranslationRequestException($"an individual value exceeds the {backendName} request limit");
