using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nutrieat.dir.src.nutrieat.Domain.Models.Product;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence.Configurations.Product
{
    public class ProductConfiguration : IEntityTypeConfiguration<ProductModel>
    {
        public void Configure(EntityTypeBuilder<ProductModel> builder)
        {
            builder.ToTable("produto");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.ProductName)
            .HasColumnName("nome")
            .IsRequired();

            builder.Property(p => p.ProductPrice)
            .HasColumnName("preco")
            .IsRequired();



        }
    }
}