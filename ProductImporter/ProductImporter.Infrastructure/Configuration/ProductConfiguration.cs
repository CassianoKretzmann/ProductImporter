using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductImporter.Domain.Entities;

namespace ProductImporter.Infrastructure.Configuration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product));

            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.Id);
            builder.HasIndex(x => x.Name);
            builder.HasIndex(x => x.Expiration);
            builder.HasIndex(x => x.ImportKey).IsUnique();

            builder
                .Property(x => x.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder
                .Property(x => x.Name)
                .HasMaxLength(255)
                .IsRequired();

            builder
                .Property(x => x.ImportKey)
                .HasMaxLength(512)
                .IsRequired();

            builder
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder
                .Property(x => x.Currency)
                .IsRequired();

            builder
                .Property(x => x.Expiration)
                .IsRequired();

            builder
                .Property(x => x.CreatedAt)
                .HasDefaultValueSql("SYSUTCDATETIME()");
        }
    }
}
