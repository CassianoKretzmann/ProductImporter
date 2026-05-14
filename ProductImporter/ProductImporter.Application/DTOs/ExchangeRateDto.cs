using ProductImporter.Domain.Entities;

namespace ProductImporter.Application.DTOs
{
    public class ExchangeRateDto
    {
        public required int ProductId { get; set; }

        public required string BaseCurrency { get; set; }

        public required string TargetCurrency { get; set; }

        public required decimal Rate { get; set; }

        public required DateTimeOffset CreatedAt { get; set; }
    }
}
