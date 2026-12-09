using AgendaClientes.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClientes.Infrastructure.Data.Configurations;

public class TelefoneConfiguration : IEntityTypeConfiguration<Telefone>
{
    public void Configure(EntityTypeBuilder<Telefone> builder)
    {
        builder.ToTable("Telefones");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Numero)
            .HasMaxLength(25)
            .IsRequired();

        builder.Property(t => t.Tipo)
            .HasMaxLength(30);
    }
}