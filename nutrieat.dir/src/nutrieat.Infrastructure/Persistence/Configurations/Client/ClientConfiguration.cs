using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using nutrieat.dir.src.nutrieat.Domain.Models.Client;

namespace nutrieat.dir.src.nutrieat.Infrastructure.Persistence.Configurations.Client
{
    public class ClientConfiguration : IEntityTypeConfiguration<ClientModel>
    {
        public void Configure(EntityTypeBuilder<ClientModel> builder)
        {
            builder.ToTable("clientes");

            builder.HasKey(client => client.Id);

            builder.Property(cliente => cliente.Name)
            .HasColumnName("nome")
            .IsRequired();

             builder.Property(cliente => cliente.PersonalDocument)
            .HasColumnName("cpf")
            .IsRequired();

             builder.Property(cliente => cliente.DateOfBirth)
            .HasColumnName("data_nascimento")
            .IsRequired();

             builder.Property(cliente => cliente.Period)
            .HasColumnName("turno")
            .IsRequired();

             builder.Property(cliente => cliente.ClassRoom)
            .HasColumnName("sala")
            .IsRequired();

             builder.Property(cliente => cliente.PhoneNumber)
            .HasColumnName("numero")
            .IsRequired();

             builder.Property(cliente => cliente.Email)
            .HasColumnName("email")
            .IsRequired();

        }
    }
}