using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductImporter.Application.Interfaces.Repositories;
using ProductImporter.Infrastructure.Persistence;
using ProductImporter.Infrastructure.Repositories;

namespace ProductImporter.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<ProductImporterDbContext>((options) =>
            {
                options.UseSqlServer(connectionString);
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
