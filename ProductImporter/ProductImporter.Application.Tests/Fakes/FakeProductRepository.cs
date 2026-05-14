using ProductImporter.Application.Interfaces.Repositories;
using ProductImporter.Domain.Entities;

namespace ProductImporter.Application.Tests.Fakes
{
    internal sealed class FakeProductRepository : IProductRepository
    {
        public List<List<Product>> CreatedProductBatches { get; } = [];
        public HashSet<string> ExistingImportKeys { get; } = new(StringComparer.OrdinalIgnoreCase);

        public Task CreateProductsAsync(IEnumerable<Product> products)
        {
            CreatedProductBatches.Add(products.ToList());
            return Task.CompletedTask;
        }

        public Task<IEnumerable<string>> GetExistingImportKeysAsync(IEnumerable<string> importKeys)
        {
            var existingKeys = importKeys.Where(ExistingImportKeys.Contains).ToList();
            return Task.FromResult<IEnumerable<string>>(existingKeys);
        }

        public IQueryable<Product> GetProductsAsync()
        {
            return Enumerable.Empty<Product>().AsQueryable();
        }
    }
}
