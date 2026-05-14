namespace ProductImporter.Application.Options
{
    public class ExchangeRateOptions
    {
        public const string SectionName = "ExchangeRate";

        public string? PrimaryBaseUrl { get; set; }

        public string? FallbackBaseUrl { get; set; } 

        public int TimeoutInSeconds { get; set; } = 10;
    }
}
