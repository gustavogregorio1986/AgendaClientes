using AgendaClientes.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClientes.Infrastructure.Data.Configurations;

public class AgendamentoConfiguration : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> builder)
    {
        builder.ToTable("Agendamentos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.DataHoraInicio)
            .IsRequired();

        builder.Property(a => a.DataHoraFim)
            .IsRequired();

        builder.Property(a => a.TipoAtendimento)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(a => a.Observacoes)
            .HasMaxLength(500);

        builder.Property(a => a.Status)
            .IsRequired();

        // Relacionamento N:1 com Cliente (evita apagar histórico de agenda em cascata)
        builder.HasOne(a => a.Cliente)
            .WithMany() // ou .WithMany(c => c.Agendamentos) se adicionar a coleção em Cliente
            .HasForeignKey(a => a.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice para agilizar consultas de agenda por período e status
        builder.HasIndex(a => new { a.DataHoraInicio, a.DataHoraFim, a.Status });

        // Índice único filtrado usando o valor numérico do status cancelado (ex.: 3)
        builder.HasIndex(a => a.DataHoraInicio)
          .IsUnique()
          .HasFilter("[Status] <> 4");
    }
}