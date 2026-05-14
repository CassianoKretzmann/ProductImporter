namespace ProductImporter.Application.Interfaces.Providers
{
    public interface IExchangeRateProvider
    {
        Task<IDictionary<string, decimal>> GetLatestRatesAsync(string baseCurrency, IEnumerable<string> targetCurrencies);
    }
}
