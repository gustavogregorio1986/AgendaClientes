using AgendaClientes.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClientes.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.NomeCliente)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.EmailCliente)
            .HasMaxLength(150);

        builder.Property(c => c.Cpf)
            .HasMaxLength(14)
            .IsRequired();

        builder.Property(c => c.Observacao)
            .HasMaxLength(500);

        // Relacionamento 1:1 com Endereco (chave estrangeira em Endereco.ClienteId)
        builder.HasOne(c => c.Endereco)
            .WithOne(e => e.Cliente)
            .HasForeignKey<Endereco>(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento 1:N com Telefone usando a propriedade ListaTel
        builder.HasMany(c => c.ListaTel)
            .WithOne(t => t.Cliente)
            .HasForeignKey(t => t.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}