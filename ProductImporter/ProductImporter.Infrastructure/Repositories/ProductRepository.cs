using Microsoft.EntityFrameworkCore;
using ProductImporter.Application.Interfaces.Repositories;
using ProductImporter.Domain.Entities;
using ProductImporter.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace ProductImporter.Infrastructure.Repositories
{
    public class ProductRepository(ProductImporterDbContext context) : IProductRepository
    {
        private readonly ProductImporterDbContext _context = context;
        private readonly DbSet<Product> _dbSet = context.Set<Product>();

        public async Task CreateProductsAsync(IEnumerable<Product> products)
        {
            await _dbSet.AddRangeAsync(products);

            await _context.SaveChangesAsync();
        }

        public IQueryable<Product> GetProductsAsync()
        {
            return _dbSet.Include(p => p.ExchangeRates).AsNoTracking();
        }

        public async Task<IEnumerable<string>> GetExistingImportKeysAsync(IEnumerable<string> importKeys)
        {
            if (!importKeys.Any())
            {
                return [];
            }

            return await _dbSet
                .Where(p => importKeys.Contains(p.ImportKey))
                .Select(p => p.ImportKey)
                .ToListAsync();
        }
    }
}
