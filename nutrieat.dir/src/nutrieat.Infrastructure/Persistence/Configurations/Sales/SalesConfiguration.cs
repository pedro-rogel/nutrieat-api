using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nutrieat.dir.src.nutrieat.Domain.Models.Sales;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence.Configurations.Sales
{
    public class SalesConfiguration : IEntityTypeConfiguration<SalesModel>
    {
        public void Configure(EntityTypeBuilder<SalesModel> builder)
        {
            builder.ToTable("SalesModel");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.ClientId)
            .HasColumnName("cliente_id");

            builder.Property(s => s.SaleDate)
            .HasColumnName("data_venda")
            .IsRequired();

            builder.Property(s => s.TotalValue)
            .HasColumnName("valor_total")
            .IsRequired();

            builder.Property(s => s.StatusPaid)
            .HasColumnName("status_pagamento")
            .IsRequired()
            .HasColumnType("paidstatus")
            .HasDefaultValue(StatusPaidEnum.PENDING);

            builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValue(DateTime.Now)
            .IsRequired();

            builder.Property(s => s.UpdatedAt)
           .HasColumnName("updated_at")
           .HasDefaultValue(DateTime.Now)
           .IsRequired();

            builder.Property(s => s.PaymentMethod)
           .HasColumnName("forma_pagamento")
           .IsRequired()
           .HasColumnType("payment-method");

           builder.HasOne(s => s.Client)
           .WithMany()
           .HasForeignKey(s => s.ClientId)
           .OnDelete(DeleteBehavior.Cascade);


        }
    }
}