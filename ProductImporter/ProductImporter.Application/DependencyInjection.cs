using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductImporter.Application.Interfaces.Providers;
using ProductImporter.Application.Interfaces.Services;
using ProductImporter.Application.Mapping;
using ProductImporter.Application.Options;
using ProductImporter.Application.Providers;
using ProductImporter.Application.Services;

namespace ProductImporter.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ProductImportOptions>(configuration.GetSection(ProductImportOptions.SectionName));
            services.Configure<ExchangeRateOptions>(configuration.GetSection(ExchangeRateOptions.SectionName));

            var exchangeRateOptions = configuration.GetSection(ExchangeRateOptions.SectionName).Get<ExchangeRateOptions>() ?? new ExchangeRateOptions();

            services.AddAutoMapper(config =>
            {
                config.AddProfile<MappingProfile>();
            });
            services.AddScoped<IProductService, ProductService>();
            services.AddHttpClient<IExchangeRateProvider, ExchangeRateProvider>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(exchangeRateOptions.TimeoutInSeconds);
            });

            return services;
        }
    }
}
