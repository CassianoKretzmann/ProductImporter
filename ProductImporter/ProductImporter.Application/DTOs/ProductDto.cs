namespace ProductImporter.Application.DTOs
{
    public class ProductDto
    {
        public string? ImportKey { get; set; }

        public required string Name { get; set; } = string.Empty;

        public required decimal Price { get; set; }

        public string? Currency { get; set; } = "USD";

        public DateTimeOffset? Expiration { get; set; }

        public List<ExchangeRateDto>? ExchangeRates { get; set; }
    }
}
