using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Infrastructure.Services;
using Xunit;

namespace PrototypingAndTestingRotoDST.Infrastructure.Tests.Services
{
    public class AzureTextTranslationServiceTests
    {
        [Fact]
        public void Ctor_ShouldThrowInvalidOperationException_WhenConfigMissing()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>())
                .Build();

            var http = new HttpClient(new FakeHttpMessageHandler(_ =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));

            Action act = () => new AzureTextTranslationService(http, cfg);

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("*Azure Translator config missing*");
        }

        [Fact]
        public async Task TranslateAsync_ShouldSendHeaders_AndReturnTranslatedTexts_WhenSuccess()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureTranslator:SubscriptionKey"] = "KEY123",
                    ["AzureTranslator:Region"] = "westeurope"
                })
                .Build();

            HttpRequestMessage? capturedRequest = null;
            string? capturedBody = null;

            var handler = new FakeHttpMessageHandler(async req =>
            {
                capturedRequest = req;

                if (req.Content != null)
                    capturedBody = await req.Content.ReadAsStringAsync();

                var json = """
                [
                  { "translations": [ { "text": "Cześć" } ] },
                  { "translations": [ { "text": "Świat" } ] }
                ]
                """;

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
            });

            var http = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example-translator/")
            };

            var sut = new AzureTextTranslationService(http, cfg);

            var result = await sut.TranslateAsync(new[] { "Hello", "World" }, to: "pl", from: "en", ct: CancellationToken.None);

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result[0].Should().Be("Cześć");
            result[1].Should().Be("Świat");

            capturedRequest.Should().NotBeNull();
            capturedRequest!.Method.Should().Be(HttpMethod.Post);
            capturedRequest.RequestUri!.ToString().Should().Contain("translate?api-version=3.0&to=pl&from=en");

            capturedRequest.Headers.TryGetValues("Ocp-Apim-Subscription-Key", out var keyValues).Should().BeTrue();
            keyValues!.Single().Should().Be("KEY123");

            capturedRequest.Headers.TryGetValues("Ocp-Apim-Subscription-Region", out var regionValues).Should().BeTrue();
            regionValues!.Single().Should().Be("westeurope");

            capturedRequest.Headers.Accept.Should().ContainSingle(h => h.MediaType == "application/json");

            capturedBody.Should().NotBeNull();
            capturedBody!.Should().Contain("\"Text\":\"Hello\"");
            capturedBody.Should().Contain("\"Text\":\"World\"");
        }

        [Fact]
        public async Task TranslateAsync_ShouldReturnEmptyStrings_WhenApiReturnsNullText()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureTranslator:SubscriptionKey"] = "KEY123",
                    ["AzureTranslator:Region"] = "westeurope"
                })
                .Build();

            var handler = new FakeHttpMessageHandler(_ =>
            {
                var json = """
                [
                  { "translations": [ { "text": null } ] }
                ]
                """;

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });
            });

            var http = new HttpClient(handler) { BaseAddress = new Uri("https://example-translator/") };
            var sut = new AzureTextTranslationService(http, cfg);

            var result = await sut.TranslateAsync(new[] { "x" }, to: "pl");

            result.Should().HaveCount(1);
            result[0].Should().BeEmpty();
        }

        [Fact]
        public async Task TranslateAsync_ShouldThrowHttpRequestException_WhenNonSuccess()
        {
            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["AzureTranslator:SubscriptionKey"] = "KEY123",
                    ["AzureTranslator:Region"] = "westeurope"
                })
                .Build();

            var handler = new FakeHttpMessageHandler(_ =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent("{\"error\":\"bad\"}", Encoding.UTF8, "application/json")
                }));

            var http = new HttpClient(handler) { BaseAddress = new Uri("https://example-translator/") };
            var sut = new AzureTextTranslationService(http, cfg);

            Func<Task> act = async () => await sut.TranslateAsync(new[] { "Hello" }, to: "pl");

            await act.Should().ThrowAsync<HttpRequestException>();
        }

        private sealed class FakeHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _handler;

            public FakeHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> handler)
            {
                _handler = handler;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => _handler(request);
        }
    }
}
