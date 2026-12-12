using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nutrieat.dir.src.nutrieat.Domain.Models.Canteen;


namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence.Configurations.Canteen
{
    public class CanteenConfiguration : IEntityTypeConfiguration<CanteenModel>
    {
        public void Configure(EntityTypeBuilder<CanteenModel> builder)
        {
            builder.ToTable("cantina");

            builder.HasKey(canteen => canteen.Id);

            builder.Property(canteen => canteen.CanteenName)
            .HasColumnName("nome")
            .IsRequired();
        }

      
    }
}