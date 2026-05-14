using ProductImporter.Application.DTOs;

namespace ProductImporter.Application.Interfaces.Services
{
    public interface IProductService
    {
        (IEnumerable<ProductDto>, int Total) GetProductsAsync(ProductFiltersDto filters);
        Task<ImportResultDto> ImportProductsFromCsvAsync(Stream fileStream);
        IAsyncEnumerable<ProductDto> ReadProductsFromCsvAsync(Stream fileStream);
    }
}
