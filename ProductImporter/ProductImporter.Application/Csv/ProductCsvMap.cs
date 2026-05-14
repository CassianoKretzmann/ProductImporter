using CsvHelper.Configuration;
using ProductImporter.Application.Converters;
using ProductImporter.Application.DTOs;

namespace ProductImporter.Application.Csv
{
    public sealed class ProductCsvMap : ClassMap<ProductDto>
    {
        public ProductCsvMap()
        {
            Map(x => x.Name).Name("name");
            Map(x => x.Price).Name("price").TypeConverter<CustomDecimalConverter>();
            Map(x => x.Currency).Name("currency").Optional();
            Map(x => x.Expiration).Name("expiration");
        }
    }
}
