using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ProductImporter.Application.Options;
using ProductImporter.Application.Providers;
using ProductImporter.Application.Tests.Fakes;
using System.Net;
using System.Text;

namespace ProductImporter.Application.Tests.Providers
{
    public class ExchangeRateProviderTests
    {
        [Fact]
        public async Task GetLatestRatesAsync_WhenPrimaryProviderSucceeds_ShouldReturnFilteredUppercaseRates()
        {
            var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                      "date": "2026-04-20",
                      "usd": {
                        "eur": 0.91,
                        "brl": 5.40,
                        "jpy": 155.00
                      }
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });

            var provider = CreateProvider(handler);

            var rates = await provider.GetLatestRatesAsync("USD", ["EUR", "BRL"]);

            Assert.Equal(2, rates.Count);
            Assert.Equal(0.91m, rates["EUR"]);
            Assert.Equal(5.40m, rates["BRL"]);
        }

        [Fact]
        public async Task GetLatestRatesAsync_WhenPrimaryProviderFails_ShouldUseFallbackProvider()
        {
            var callCount = 0;
            var handler = new StubHttpMessageHandler(_ =>
            {
                callCount++;

                if (callCount == 1)
                {
                    return new HttpResponseMessage(HttpStatusCode.InternalServerError);
                }

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """
                        {
                          "date": "2026-04-20",
                          "usd": {
                            "eur": 0.91
                          }
                        }
                        """,
                        Encoding.UTF8,
                        "application/json")
                };
            });

            var provider = CreateProvider(handler);

            var rates = await provider.GetLatestRatesAsync("USD", ["EUR"]);

            Assert.Single(rates);
            Assert.Equal(0.91m, rates["EUR"]);
            Assert.Equal(2, callCount);
        }

        private static ExchangeRateProvider CreateProvider(HttpMessageHandler handler)
        {
            IOptions<ExchangeRateOptions> exchangeRateOptions = new OptionsWrapper<ExchangeRateOptions>(
                new ExchangeRateOptions());
            exchangeRateOptions.Value.PrimaryBaseUrl = "https://cdn.jsdelivr.net/npm/@fawazahmed0/currency-api@latest/v1/";
            exchangeRateOptions.Value.FallbackBaseUrl = "https://latest.currency-api.pages.dev/v1/";

            return new ExchangeRateProvider(
                new HttpClient(handler),
                exchangeRateOptions,
                NullLogger<ExchangeRateProvider>.Instance);
        }
    }
}
