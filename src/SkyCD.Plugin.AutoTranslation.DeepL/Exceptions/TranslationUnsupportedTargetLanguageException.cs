namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal sealed class TranslationUnsupportedTargetLanguageException()
    : TranslationRequestException("the target language is not supported by the service");
