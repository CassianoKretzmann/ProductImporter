using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductImporter.Domain.Entities;

namespace ProductImporter.Infrastructure.Configuration
{
    public class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
    {
        public void Configure(EntityTypeBuilder<ExchangeRate> builder)
        {
            builder.ToTable(nameof(ExchangeRate));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.BaseCurrency)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(x => x.TargetCurrency)
                .HasMaxLength(10)
                .IsRequired();

            builder.Property(x => x.Rate)
                .HasColumnType("decimal(18,6)")
                .IsRequired();

            builder.HasIndex(x => new { x.ProductId, x.TargetCurrency })
                .IsUnique();

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasOne(x => x.Product)
                .WithMany(x => x.ExchangeRates)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        }
    }
}
