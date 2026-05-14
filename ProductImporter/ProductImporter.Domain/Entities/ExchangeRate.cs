namespace ProductImporter.Domain.Entities
{
    public sealed class ExchangeRate
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public required string BaseCurrency { get; set; }

        public required string TargetCurrency { get; set; }

        public required decimal Rate { get; set; }

        public required DateTimeOffset CreatedAt { get; set; }

        public required Product Product { get; set; }
    }
}
