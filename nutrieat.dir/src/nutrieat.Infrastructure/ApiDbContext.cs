using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using nutrieat.dir.src.nutrieat.Domain.Admin;
using nutrieat.API.src.models.Client;
using nutrieat.API.src.models.Product;
using nutrieat.API.src.models.Sales;
using nutrieat.API.src.models.Canteen;


namespace nutrieat.API.src.ApiDbContext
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

            builder.HasPostgresEnum<StatusPaidEnum>(name: "paidstatus");

            builder.Entity<SalesModel>(entity =>
            {
                entity.Property(p => p.StatusPaid).HasColumnType("paidstatus");
                entity.Property(p => p.PaymentMethod).HasColumnType("payment-method");
            });
        }

    }
}
