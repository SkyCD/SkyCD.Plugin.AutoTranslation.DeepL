namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal sealed class TranslationEmptyResultException()
    : TranslationRequestException("the service returned an empty result");
