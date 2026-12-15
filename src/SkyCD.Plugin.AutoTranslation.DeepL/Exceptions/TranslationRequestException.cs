using System;

namespace SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;

internal abstract class TranslationRequestException(string reason, Exception? inner = null)
    : InvalidOperationException($"Translation failed: {reason}", inner);
