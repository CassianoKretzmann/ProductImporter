namespace ProductImporter.Domain.Entities
{
    public sealed class Product
    {
        public required int Id { get; set; }

        public required string ImportKey { get; set; }

        public required string Name { get; set; }

        public required decimal Price { get; set; }

        public required string Currency { get; set; } = "USD";

        public required DateTimeOffset Expiration { get; set; }

        public required DateTimeOffset CreatedAt { get; set; }

        public required List<ExchangeRate> ExchangeRates { get; set; }
    }
}
