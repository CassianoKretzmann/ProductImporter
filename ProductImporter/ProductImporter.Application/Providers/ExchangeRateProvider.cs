using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductImporter.Application.Interfaces.Providers;
using ProductImporter.Application.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProductImporter.Application.Providers
{
    public class ExchangeRateProvider(HttpClient httpClient, IOptions<ExchangeRateOptions> options, ILogger<ExchangeRateProvider> logger) : IExchangeRateProvider
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly ExchangeRateOptions _options = options.Value;
        private readonly ILogger<ExchangeRateProvider> _logger = logger;

        public async Task<IDictionary<string, decimal>> GetLatestRatesAsync(
            string baseCurrency,
            IEnumerable<string> targetCurrencies)
        {
            baseCurrency = baseCurrency.ToLower();

            var endpoint = $"currencies/{baseCurrency}.json";

            _logger.LogInformation("Requesting exchange rates for base currency {BaseCurrency}.", baseCurrency.ToUpperInvariant());

            var rates = await TryFetchRatesAsync(_options.PrimaryBaseUrl + endpoint);

            if (rates is null)
            {
                _logger.LogWarning(
                    "Primary exchange rate provider failed for base currency {BaseCurrency}. Falling back to secondary provider.",
                    baseCurrency.ToUpperInvariant());

                rates = await TryFetchRatesAsync(_options.FallbackBaseUrl + endpoint);
            }

            if (rates is null)
            {
                _logger.LogError("All exchange rate providers failed for base currency {BaseCurrency}.", baseCurrency.ToUpperInvariant());
                throw new InvalidOperationException("Failed to retrieve exchange rates from all providers.");
            }

            var filteredRates = targetCurrencies
                .Select(c => c.ToLower())
                .Where(c => rates.ContainsKey(c))
                .ToDictionary(
                    c => c.ToUpper(),
                    c => rates[c]
                );

            _logger.LogInformation(
                "Retrieved {RateCount} exchange rates for base currency {BaseCurrency}.",
                filteredRates.Count,
                baseCurrency.ToUpperInvariant());

            return filteredRates;
        }

        private async Task<Dictionary<string, decimal>?> TryFetchRatesAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<Dictionary<string, object>>(url);

                if (response is null)
                    return null;

                var baseCurrency = response.Keys.FirstOrDefault(k => k != "date");

                if (baseCurrency is null || !response.TryGetValue(baseCurrency, out var ratesObj))
                    return null;

                var rates = ((JsonElement)ratesObj)
                    .EnumerateObject()
                    .ToDictionary(x => x.Name, x => x.Value.GetDecimal());

                return rates;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Exchange rate request failed for URL {Url}.", url);
                return null;
            }
        }
    }
}
