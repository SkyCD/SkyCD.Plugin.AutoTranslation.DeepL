namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal sealed class TranslationUnexpectedResultCountException()
    : TranslationRequestException("the service returned an unexpected number of results");
