using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PrototypingAndTestingRotoDST.Application.Common.Interfaces;

namespace PrototypingAndTestingRotoDST.Infrastructure.Services
{
    public class AzureTextTranslationService : ITextTranslationService
    {
        private readonly HttpClient _http;
        private readonly string _subscriptionKey;
        private readonly string _region;

        public AzureTextTranslationService(HttpClient http, IConfiguration cfg)
        {
            _http = http;
            _subscriptionKey = cfg["AzureTranslator:SubscriptionKey"] ?? "";
            _region = cfg["AzureTranslator:Region"] ?? "";
            if (string.IsNullOrWhiteSpace(_subscriptionKey) || string.IsNullOrWhiteSpace(_region))
                throw new InvalidOperationException("Azure Translator config missing. Add AzureTranslator:SubscriptionKey and Region in appsettings.");
        }

        public async Task<IReadOnlyList<string>> TranslateAsync(IEnumerable<string> texts, string to, string? from = null, CancellationToken ct = default)
        {
            var uri = $"translate?api-version=3.0&to={to}";
            if (!string.IsNullOrWhiteSpace(from)) uri += $"&from={from}";

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            _http.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", _region);
            _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var payload = texts.Select(t => new { Text = t ?? string.Empty });
            using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var resp = await _http.PostAsync(uri, content, ct);
            resp.EnsureSuccessStatusCode();

            using var stream = await resp.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var list = new List<string>();
            foreach (var item in doc.RootElement.EnumerateArray())
            {
                var translated = item.GetProperty("translations")[0].GetProperty("text").GetString() ?? "";
                list.Add(translated);
            }
            return list;
        }
    }
}
