using ProductImporter.Domain.Entities;
using System.Linq.Expressions;

namespace ProductImporter.Application.Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task CreateProductsAsync(IEnumerable<Product> products);
        IQueryable<Product> GetProductsAsync();
        Task<IEnumerable<string>> GetExistingImportKeysAsync(IEnumerable<string> importKeys);
    }
}
