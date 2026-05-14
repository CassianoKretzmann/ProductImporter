using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ProductImporter.Application.DTOs;
using ProductImporter.Application.Tests.Fakes;
using ProductImporter.Application.Interfaces.Providers;
using ProductImporter.Application.Interfaces.Repositories;
using ProductImporter.Application.Mapping;
using ProductImporter.Application.Options;
using ProductImporter.Application.Services;
using System.Text;

namespace ProductImporter.Application.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly IMapper _mapper;

        public ProductServiceTests()
        {
            var configuration = new MapperConfiguration(
                cfg => cfg.AddProfile<MappingProfile>(),
                NullLoggerFactory.Instance);
            _mapper = configuration.CreateMapper();
        }

        [Fact]
        public async Task ReadProductsFromCsvAsync_WhenFileIsEmpty_ShouldThrowInvalidDataException()
        {
            var service = CreateService();
            await using var stream = CreateStream(string.Empty);

            var exception = await Assert.ThrowsAsync<InvalidDataException>(async () =>
            {
                await foreach (var _ in service.ReadProductsFromCsvAsync(stream))
                {
                }
            });

            Assert.Equal("The CSV file is empty.", exception.Message);
        }

        [Fact]
        public async Task ReadProductsFromCsvAsync_WhenRequiredHeadersAreMissing_ShouldThrowInvalidDataException()
        {
            var service = CreateService();
            await using var stream = CreateStream("name;price\r\nNotebook;100.50");

            var exception = await Assert.ThrowsAsync<InvalidDataException>(async () =>
            {
                await foreach (var _ in service.ReadProductsFromCsvAsync(stream))
                {
                }
            });

            Assert.Contains("Missing: expiration", exception.Message);
        }

        [Fact]
        public async Task ReadProductsFromCsvAsync_WhenCsvIsValid_ShouldParseProducts()
        {
            var service = CreateService();
            await using var stream = CreateStream(
                "name;price;expiration\r\n" +
                "Notebook;$115.55;2026-04-20T00:00:00Z");

            var products = new List<ProductDto>();

            await foreach (var product in service.ReadProductsFromCsvAsync(stream))
            {
                products.Add(product);
            }

            var importedProduct = Assert.Single(products);
            Assert.Equal("Notebook", importedProduct.Name);
            Assert.Equal(115.55m, importedProduct.Price);
            Assert.Equal(DateTimeOffset.Parse("2026-04-20T00:00:00Z"), importedProduct.Expiration);
        }

        [Fact]
        public async Task ImportProductsFromCsvAsync_WhenProductsAreValid_ShouldImportAndPersistExchangeRates()
        {
            var repository = new FakeProductRepository();
            var exchangeRateProvider = new FakeExchangeRateProvider(new Dictionary<string, IDictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = new Dictionary<string, decimal>
                {
                    ["EUR"] = 0.91m,
                    ["BRL"] = 5.40m
                }
            });

            var service = CreateService(repository, exchangeRateProvider);
            await using var stream = CreateStream(
                "name;price;expiration\r\n" +
                "Notebook;100;2026-04-20T00:00:00Z\r\n" +
                "Mouse;25;2026-05-01T00:00:00Z");

            var result = await service.ImportProductsFromCsvAsync(stream);

            Assert.True(result.Success);
            Assert.Equal(2, result.ImportedCount);
            Assert.Single(repository.CreatedProductBatches);
            Assert.Equal(2, repository.CreatedProductBatches[0].Count);
            Assert.All(repository.CreatedProductBatches[0], product =>
            {
                Assert.Equal(2, product.ExchangeRates.Count);
                Assert.All(product.ExchangeRates, rate => Assert.Equal("USD", rate.BaseCurrency));
            });
            Assert.Single(exchangeRateProvider.Requests);
        }

        [Fact]
        public async Task ImportProductsFromCsvAsync_WhenDuplicateRowsExist_ShouldImportOnlyUniqueProducts()
        {
            var repository = new FakeProductRepository();
            var exchangeRateProvider = new FakeExchangeRateProvider(new Dictionary<string, IDictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = new Dictionary<string, decimal>
                {
                    ["EUR"] = 0.91m
                }
            });

            var service = CreateService(repository, exchangeRateProvider);
            await using var stream = CreateStream(
                "name;price;expiration\r\n" +
                "Notebook;100;2026-04-20T00:00:00Z\r\n" +
                "Notebook;100;2026-04-20T00:00:00Z");

            var result = await service.ImportProductsFromCsvAsync(stream);

            Assert.True(result.Success);
            Assert.Equal(1, result.ImportedCount);
            Assert.Single(repository.CreatedProductBatches);
            Assert.Single(repository.CreatedProductBatches[0]);
        }

        [Fact]
        public async Task ImportProductsFromCsvAsync_WhenRowNameIsEmpty_ShouldSkipThatRow()
        {
            var repository = new FakeProductRepository();
            var exchangeRateProvider = new FakeExchangeRateProvider(new Dictionary<string, IDictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase)
            {
                ["USD"] = new Dictionary<string, decimal>
                {
                    ["EUR"] = 0.91m
                }
            });

            var service = CreateService(repository, exchangeRateProvider);
            await using var stream = CreateStream(
                "name;price;expiration\r\n" +
                ";100;2026-04-20T00:00:00Z\r\n" +
                "Notebook;150;2026-05-01T00:00:00Z");

            var result = await service.ImportProductsFromCsvAsync(stream);

            Assert.True(result.Success);
            Assert.Equal(1, result.ImportedCount);
            Assert.Single(repository.CreatedProductBatches);
            Assert.Single(repository.CreatedProductBatches[0]);
            Assert.Equal("Notebook", repository.CreatedProductBatches[0][0].Name);
        }

        private ProductService CreateService(
            IProductRepository? repository = null,
            IExchangeRateProvider? exchangeRateProvider = null)
        {
            IOptions<ProductImportOptions> productImportOptions = new OptionsWrapper<ProductImportOptions>(
                new ProductImportOptions());
            productImportOptions.Value.TargetCurrencies = ["USD", "EUR", "GBP", "BRL", "JPY"];

            return new ProductService(
                _mapper,
                repository ?? new FakeProductRepository(),
                exchangeRateProvider ?? new FakeExchangeRateProvider(),
                productImportOptions,
                NullLogger<ProductService>.Instance);
        }

        private static MemoryStream CreateStream(string content)
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(content));
        }
    }
}
