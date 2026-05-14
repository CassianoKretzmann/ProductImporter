using ProductImporter.Application.Interfaces.Providers;

namespace ProductImporter.Application.Tests.Fakes
{
    internal sealed class FakeExchangeRateProvider : IExchangeRateProvider
    {
        private readonly IDictionary<string, IDictionary<string, decimal>> _ratesByCurrency;

        public FakeExchangeRateProvider(IDictionary<string, IDictionary<string, decimal>>? ratesByCurrency = null)
        {
            _ratesByCurrency = ratesByCurrency ?? new Dictionary<string, IDictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = new Dictionary<string, decimal> { ["EUR"] = 0.91m }
            };
        }

        public List<string> Requests { get; } = [];

        public Task<IDictionary<string, decimal>> GetLatestRatesAsync(string baseCurrency, IEnumerable<string> targetCurrencies)
        {
            Requests.Add(baseCurrency);

            if (!_ratesByCurrency.TryGetValue(baseCurrency, out var rates))
            {
                return Task.FromResult<IDictionary<string, decimal>>(new Dictionary<string, decimal>());
            }

            var filteredRates = rates
                .Where(rate => targetCurrencies.Contains(rate.Key, StringComparer.OrdinalIgnoreCase))
                .ToDictionary(rate => rate.Key, rate => rate.Value, StringComparer.OrdinalIgnoreCase);

            return Task.FromResult<IDictionary<string, decimal>>(filteredRates);
        }
    }
}
