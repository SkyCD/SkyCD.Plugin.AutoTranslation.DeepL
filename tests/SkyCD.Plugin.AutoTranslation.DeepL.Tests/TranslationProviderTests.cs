using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.AutoTranslation.DeepL;
using SkyCD.Plugin.AutoTranslation.DeepL.Configuration;
using SkyCD.Plugin.AutoTranslation.DeepL.Translation;
using Xunit;

namespace SkyCD.Plugin.AutoTranslation.DeepL.Tests;

public sealed class TranslationProviderTests
{
    [Theory]
    [InlineData("deepl-free", "https://api-free.deepl.com/v2/translate")]
    [InlineData("deepl-pro", "https://api.deepl.com/v2/translate")]
    public async Task ExplicitMethodUsesItsSavedCredentials(string backend, string endpoint)
    {
        using var client = new HttpClient(new TranslationHandler(endpoint));
        var settings = new Dictionary<string, string?>
        {
            ["backend"] = "deepl-pro",
            [$"{backend}.apiKey"] = "test-key"
        };
        var method = TranslationBackend.All.Single(candidate => candidate.Id == backend);

        var result = await new TranslationClient(httpClient: client).TranslateAsync(
            settings, ["Story"], "en", "lt", CancellationToken.None, method);

        Assert.Equal("Istorija", Assert.Single(result));
    }

    [Theory]
    [InlineData("deepl-free", "{\"translations\":[{\"text\":\"\"}]}")]
    [InlineData("deepl-free", "{\"translations\":[{\"text\":\"   \"}]}")]
    [InlineData("deepl-pro", "{\"translations\":[{\"text\":\"\"}]}")]
    [InlineData("deepl-pro", "{\"translations\":[{\"text\":\"   \"}]}")]
    public async Task ProviderRejectsBlankTranslationResults(string backend, string response)
    {
        using var client = new HttpClient(new FixedResponseHandler(response));
        var provider = new TranslationTestClient(client);
        provider.ApplySettings(new Dictionary<string, string?>
        {
            ["backend"] = backend,
            [$"{backend}.apiKey"] = "test-key"
        });

        var exception = await Assert.ThrowsAnyAsync<InvalidOperationException>(
            () => provider.TranslateAsync(["Hello world"], "de", CancellationToken.None));

        Assert.Contains("service returned an empty result", exception.Message);
    }

    private sealed class TranslationHandler(string endpoint) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal(endpoint, request.RequestUri!.AbsoluteUri);
            using var body = JsonDocument.Parse(request.Content!.ReadAsStringAsync(cancellationToken).GetAwaiter().GetResult());
            var root = body.RootElement;
            Assert.Equal("DeepL-Auth-Key test-key", Assert.Single(request.Headers.GetValues("Authorization")));
            Assert.Equal("LT", root.GetProperty("target_lang").GetString());
            Assert.Equal("EN", root.GetProperty("source_lang").GetString());
            Assert.Equal("Story", root.GetProperty("text")[0].GetString());
            var response = """{"translations":[{"text":"Istorija"}]}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(response)
            });
        }
    }

    private sealed class FixedResponseHandler(string response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(response)
            });
    }
}
