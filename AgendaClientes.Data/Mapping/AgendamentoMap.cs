using AgendaClientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClientes.Infrastructure.Data.Mappings; // ajusta o namespace se for outro

public class AgendamentoMap : IEntityTypeConfiguration<Agendamento>
{
    public void Configure(EntityTypeBuilder<Agendamento> builder)
    {
        builder.ToTable("Agendamentos");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.ClienteId)
            .IsRequired();

        builder.HasOne(a => a.Cliente)
            .WithMany() // ou .WithMany(c => c.Agendamentos) se tiveres a coleção no Cliente
            .HasForeignKey(a => a.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(a => a.DataHoraInicio)
            .IsRequired();

        builder.Property(a => a.DataHoraFim)
            .IsRequired();

        builder.Property(a => a.TipoAtendimento)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(a => a.Observacoes)
            .HasMaxLength(500);

        builder.Property(a => a.Status)
            .IsRequired();

        builder.Ignore(a => a.AlteradoPor);
        builder.Ignore(a => a.AlteradoEm);
        builder.Ignore(a => a.CanceladoPor);
        builder.Ignore(a => a.CanceladoEm);
        builder.Ignore(a => a.MotivoCancelamento);
    }
}