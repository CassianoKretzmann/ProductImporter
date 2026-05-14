using AutoMapper;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductImporter.Application.Csv;
using ProductImporter.Application.DTOs;
using ProductImporter.Application.Interfaces.Providers;
using ProductImporter.Application.Interfaces.Repositories;
using ProductImporter.Application.Interfaces.Services;
using ProductImporter.Application.Options;
using ProductImporter.Domain.Entities;
using System.Globalization;
using System.Text;

namespace ProductImporter.Application.Services
{
    public class ProductService(IMapper mapper, IProductRepository productRepository, IExchangeRateProvider exchangeRateProvider, IOptions<ProductImportOptions> options, ILogger<ProductService> logger) : IProductService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IExchangeRateProvider _exchangeRateProvider = exchangeRateProvider;
        private readonly IProductRepository _productRepository = productRepository;
        private readonly ProductImportOptions _options = options.Value;
        private readonly ILogger<ProductService> _logger = logger;
        private static readonly string[] RequiredCsvHeaders = ["name", "price", "expiration"];

        public (IEnumerable<ProductDto>, int Total) GetProductsAsync(ProductFiltersDto filters)
        {
            var query = _productRepository.GetProductsAsync()
                .ApplyFilters(filters)
                .ApplySorting(filters);

            var total = query.Count();

            var products = query
                .ApplyPagination(filters)
                .ToList();

            return (_mapper.Map<List<ProductDto>>(products), total);
        }

        public async Task<ImportResultDto> ImportProductsFromCsvAsync(Stream fileStream)
        {
            var processedCount = 0;
            var importedCount = 0;
            try
            {
                _logger.LogInformation("Starting CSV product import.");

                var exchangeRatesByCurrency = new Dictionary<string, List<ExchangeRateDto>>(StringComparer.OrdinalIgnoreCase);
                var productsBatch = new List<ProductDto>();
                var importKeysBatch = new List<string>();
                var seenImportKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                await foreach (var record in ReadProductsFromCsvAsync(fileStream))
                {
                    processedCount++;
                    var importKey = GenerateImportKey(record);
                    if (!seenImportKeys.Add(importKey))
                        continue;

                    if (string.IsNullOrEmpty(record.Name))
                    {
                        continue;
                    }

                    var currency = string.IsNullOrWhiteSpace(record.Currency)
                        ? "USD"
                        : record.Currency.ToUpperInvariant();

                    if (!exchangeRatesByCurrency.TryGetValue(currency, out var exchangeRates))
                    {
                        _logger.LogInformation("Fetching exchange rates for base currency {BaseCurrency}.", currency);

                        exchangeRates = [.. (await _exchangeRateProvider.GetLatestRatesAsync(currency, _options.TargetCurrencies))
                            .Select(rate => new ExchangeRateDto
                            {
                                ProductId = 0,
                                BaseCurrency = currency,
                                TargetCurrency = rate.Key,
                                Rate = rate.Value,
                                CreatedAt = DateTimeOffset.UtcNow
                            })];

                        exchangeRatesByCurrency[currency] = exchangeRates;
                    }

                    importKeysBatch.Add(importKey);
                    productsBatch.Add(new ProductDto
                    {
                        Name = record.Name,
                        Price = record.Price,
                        Currency = currency,
                        Expiration = record.Expiration,
                        ImportKey = importKey,
                        ExchangeRates = [.. exchangeRates
                            .Select(rate => new ExchangeRateDto
                            {
                                ProductId = 0,
                                BaseCurrency = rate.BaseCurrency,
                                TargetCurrency = rate.TargetCurrency,
                                Rate = rate.Rate,
                                CreatedAt = rate.CreatedAt
                            })]
                    });

                    if (productsBatch.Count >= _options.BatchSize)
                    {
                        var existingKeys = (await _productRepository.GetExistingImportKeysAsync(importKeysBatch))
                            .ToHashSet(StringComparer.OrdinalIgnoreCase);
                        var newProducts = productsBatch
                            .Where(p => p.ImportKey is not null && !existingKeys.Contains(p.ImportKey))
                            .ToList();

                        if (newProducts.Count != 0)
                        {
                            await _productRepository.CreateProductsAsync(_mapper.Map<List<Product>>(newProducts));
                            importedCount += newProducts.Count;
                            _logger.LogInformation(
                                "Imported batch with {ImportedCount} new products after processing {ProcessedCount} records.",
                                newProducts.Count,
                                processedCount);
                        }

                        productsBatch.Clear();
                        importKeysBatch.Clear();
                    }
                }

                if (productsBatch.Count > 0)
                {
                    var existingKeys = (await _productRepository.GetExistingImportKeysAsync(importKeysBatch))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    var newProducts = productsBatch
                        .Where(p => p.ImportKey is not null && !existingKeys.Contains(p.ImportKey))
                        .ToList();

                    if (newProducts.Count != 0)
                    {
                        await _productRepository.CreateProductsAsync(_mapper.Map<List<Product>>(newProducts));
                        importedCount += newProducts.Count;
                        _logger.LogInformation(
                            "Imported final batch with {ImportedCount} new products after processing {ProcessedCount} records.",
                            newProducts.Count,
                            processedCount);
                    }
                }

                _logger.LogInformation(
                    "CSV product import completed. Processed {ProcessedCount} records and imported {ImportedCount} new products.",
                    processedCount,
                    importedCount);

                return new ImportResultDto
                {
                    Success = true,
                    ImportedCount = importedCount,
                    Message = importedCount == 0
                        ? "No new products were imported because all rows already existed or were duplicates."
                        : $"Products imported successfully. {importedCount} new product(s) added."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "CSV product import failed after processing {ProcessedCount} records and importing {ImportedCount} products.",
                    processedCount,
                    importedCount);

                return new ImportResultDto
                {
                    Success = false,
                    ImportedCount = importedCount,
                    Message = $"Error importing products after processing {processedCount} items: {ex.Message}"
                };
            }
        }

        private static string GenerateImportKey(ProductDto record)
        {
            return $"{record.Name}|{record.Price}|{record.Currency}|{record.Expiration:O}";
        }

        public async IAsyncEnumerable<ProductDto> ReadProductsFromCsvAsync(Stream fileStream)
        {
            using var reader = new StreamReader(fileStream);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ";",
                Encoding = Encoding.UTF8,
                PrepareHeaderForMatch = args => args.Header.ToLower(),
                HeaderValidated = null,
                MissingFieldFound = null
            });

            csv.Context.RegisterClassMap<ProductCsvMap>();

            if (!await csv.ReadAsync())
            {
                _logger.LogWarning("CSV import failed because the file is empty.");
                throw new InvalidDataException("The CSV file is empty.");
            }

            csv.ReadHeader();

            var headers = csv.HeaderRecord ?? [];
            var missingHeaders = RequiredCsvHeaders
                .Where(requiredHeader => !headers.Contains(requiredHeader, StringComparer.OrdinalIgnoreCase))
                .ToList();

            if (missingHeaders.Count != 0)
                {
                    _logger.LogWarning(
                        "CSV import failed because required headers are missing. Missing headers: {MissingHeaders}.",
                        string.Join(", ", missingHeaders));

                throw new InvalidDataException(
                    $"The CSV file must contain at least the following headers: {string.Join(", ", RequiredCsvHeaders)}. Missing: {string.Join(", ", missingHeaders)}.");
            }

            await foreach (var record in csv.GetRecordsAsync<ProductDto>())
            {
                yield return record;
            }
        }
    }
}
