using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using nutrieat.dir.src.nutrieat.Domain.Models.Admin;
using nutrieat.dir.src.nutrieat.Domain.Models.Canteen;
using nutrieat.dir.src.nutrieat.Domain.Models.Client;
using nutrieat.dir.src.nutrieat.Domain.Models.Product;
using nutrieat.dir.src.nutrieat.Domain.Models.Sales;


namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence
{
    public class ApiDbContext(DbContextOptions<ApiDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<ProductModel> Product { get; set; }
        public DbSet<ClientModel> ClientModel { get; set; }
        public DbSet<AdminModel> AdminModel { get; set; }
        public DbSet<SalesModel> SalesModel { get; set; }
        public DbSet<CanteenModel> CantennModel { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApiDbContext).Assembly);

            builder.HasPostgresEnum<StatusPaidEnum>(name: "paidstatus");

            builder.Entity<SalesModel>(entity =>
            {
                entity.Property(p => p.StatusPaid).HasColumnType("paidstatus");
                entity.Property(p => p.PaymentMethod).HasColumnType("payment-method");
            });

        }

    }
}
