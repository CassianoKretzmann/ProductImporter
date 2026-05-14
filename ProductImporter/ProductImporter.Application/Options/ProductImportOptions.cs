namespace ProductImporter.Application.Options
{
    public class ProductImportOptions
    {
        public const string SectionName = "ProductImport";

        public int BatchSize { get; set; } = 1000;

        public string[]? TargetCurrencies { get; set; }
    }
}
