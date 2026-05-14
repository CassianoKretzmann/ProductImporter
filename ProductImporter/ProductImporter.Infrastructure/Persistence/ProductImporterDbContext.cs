using Microsoft.EntityFrameworkCore;
using ProductImporter.Domain.Entities;

namespace ProductImporter.Infrastructure.Persistence
{
    public class ProductImporterDbContext(DbContextOptions<ProductImporterDbContext> options) : DbContext(options)
    {
        public required DbSet<Product> Product { get; set; }
        public required DbSet<ExchangeRate> ExchangeRate { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductImporterDbContext).Assembly);
        }
    }
}
