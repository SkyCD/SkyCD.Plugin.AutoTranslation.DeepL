using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.AutoTranslation.DeepL.Configuration;
using SkyCD.Plugin.AutoTranslation.DeepL.Exceptions;
using SkyCD.Plugin.AutoTranslation.DeepL.Parsing;

namespace SkyCD.Plugin.AutoTranslation.DeepL.Translation;

internal sealed class TranslationClient(HttpClient? httpClient = null)
{
    private const int BatchLimit = 25;
    private const int DeepLBodyLimit = 128 * 1024;


    private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(20) };
    private readonly HttpClient client = httpClient ?? Client;

    public async Task<IReadOnlyList<string>> TranslateAsync(IReadOnlyDictionary<string, string?> current,
        IReadOnlyList<string> values, string? sourceLanguage, string language, CancellationToken cancellationToken,
        TranslationBackend? backend = null)
    {
        if (values.Count == 0)
        {
            return [];
        }

        var selected = backend ?? TranslationBackend.FromSettings(current);
        var key = selected.ApiKeySetting is { } keySetting
            ? current.GetValueOrDefault(keySetting)?.Trim() ?? string.Empty
            : string.Empty;
        if (selected.ApiKeySetting is not null && string.IsNullOrWhiteSpace(key))
        {
            throw new TranslationMissingApiKeyException(selected.Name);
        }

        var translated = new List<string>(values.Count);
        foreach (var batch in GetBatches(values, selected, sourceLanguage, language))
        {
            using var request = CreateRequest(selected, batch, sourceLanguage, language, key);
            try
            {
                using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                    if (TranslationProviderErrorClassifier.IsUnsupportedTargetLanguage(response.StatusCode, errorBody))
                    {
                        throw new TranslationUnsupportedTargetLanguageException();
                    }
                }

                response.EnsureSuccessStatusCode();
                using var result = await response.Content.ReadFromJsonAsync<JsonDocument>(
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                var root = result!.RootElement;
                var items = root.GetProperty("translations");
                if (items.GetArrayLength() != batch.Length)
                {
                    throw new TranslationUnexpectedResultCountException();
                }

                foreach (var item in items.EnumerateArray())
                {
                    var value = item.GetProperty("text");

                    if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                    {
                        throw new TranslationEmptyResultException();
                    }

                    translated.Add(value.GetString()!);
                }
            }
            catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TranslationTimeoutException(exception);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or KeyNotFoundException)
            {
                throw new TranslationServiceFailureException(exception);
            }
        }

        return translated;
    }

    private static IEnumerable<string[]> GetBatches(
        IReadOnlyList<string> values, TranslationBackend backend, string? sourceLanguage, string language) =>
        BatchBySize(values, backend.Name, DeepLBodyLimit,
            JsonSerializer.SerializeToUtf8Bytes(new DeepLPayload([], language.ToUpperInvariant(), sourceLanguage?.ToUpperInvariant()), JsonSerializerOptions.Web).Length,
            static value => JsonSerializer.SerializeToUtf8Bytes(value, JsonSerializerOptions.Web).Length, separatorSize: 1);

    private static IEnumerable<string[]> BatchBySize(
        IReadOnlyList<string> values, string backendName, int limit, int baseSize,
        Func<string, int> measure, int separatorSize = 0)
    {
        var batch = new List<string>(BatchLimit);
        var size = baseSize;
        foreach (var value in values)
        {
            var valueSize = measure(value);
            if (valueSize > limit - baseSize)
            {
                throw new TranslationValueSizeLimitException(backendName);
            }

            var separator = batch.Count > 0 ? separatorSize : 0;
            if (batch.Count == BatchLimit || valueSize > limit - size - separator)
            {
                yield return batch.ToArray();
                batch.Clear();
                size = baseSize;
                separator = 0;
            }

            batch.Add(value);
            size += valueSize + separator;
        }

        if (batch.Count > 0) yield return batch.ToArray();
    }

    private sealed record DeepLPayload(string[] Text, [property: JsonPropertyName("target_lang")] string TargetLang,
        [property: JsonPropertyName("source_lang"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? SourceLang);

    private static HttpRequestMessage CreateRequest(TranslationBackend backend, string[] batch,
        string? sourceLanguage, string language, string key)
    {
        var endpoint = backend.Id == "deepl-free" ? "https://api-free.deepl.com/v2/translate" : "https://api.deepl.com/v2/translate";
        var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Add("Authorization", "DeepL-Auth-Key " + key);
        request.Content = JsonContent.Create(new DeepLPayload(batch, language.ToUpperInvariant(), sourceLanguage?.ToUpperInvariant()), options: JsonSerializerOptions.Web);
        return request;
    }
}
