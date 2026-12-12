using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence.Configurations.Admin
{
    public class AdminConfiguration : IEntityTypeConfiguration<AdminModel>
    {
        public void Configure(EntityTypeBuilder<AdminModel> builder)
        {
            builder.ToTable("admin");

            builder.HasKey(admin => admin.Id);

            builder.Property(admin => admin.UserId)
            .HasColumnName("user_id")
            .IsRequired();

            builder.Property(admin => admin.CanteenId)
            .HasColumnName("cantina_id");

            builder.Property(admin => admin.AdminName)
            .HasColumnName("nome")
            .IsRequired();

            builder.Property(admin => admin.AdminDocument)
            .HasColumnName("cpf")
            .IsRequired();

            builder.Property(admin => admin.AdminEmail)
            .HasColumnName("email")
            .IsRequired();

            builder.Property(admin => admin.AdminPassword)
            .HasColumnName("senha")
            .IsRequired();

            builder.Property(admin => admin.AdminPhoneNumber)
            .HasColumnName("celular")
            .IsRequired();

            builder.HasOne(admin => admin.CanteenModel)
            .WithMany(canteen => canteen.Admins)
            .HasForeignKey(admin => admin.CanteenId);

            builder.HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<AdminModel>(admin => admin.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        }

    }
}