using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Eventos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgendaClientes.Infrastructure.Persistence.Configurations;

public sealed class EventoAgendaProcessadoConfiguration
    : IEntityTypeConfiguration<EventoAgendaProcessado>
{
    public void Configure(EntityTypeBuilder<EventoAgendaProcessado> builder)
    {
        builder.ToTable("EventosAgendaProcessados");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever(); // Id é gerado no construtor da entidade

        builder.Property(x => x.EventoId)
            .IsRequired();

        // Garante idempotência no banco: impede processar o mesmo EventoId duas vezes
        builder.HasIndex(x => x.EventoId)
            .IsUnique()
            .HasDatabaseName("IX_EventosAgendaProcessados_EventoId");

        builder.Property(x => x.AgendamentoId)
            .IsRequired();

        builder.HasIndex(x => x.AgendamentoId)
            .HasDatabaseName("IX_EventosAgendaProcessados_AgendamentoId");

        builder.Property(x => x.TipoEvento)
            .HasConversion<int>() // Ou .HasConversion<string>().HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.OcorridoEmUtc)
            .IsRequired();

        builder.Property(x => x.ProcessadoEmUtc)
            .IsRequired();

        builder.Property(x => x.MotivoCancelamento)
            .HasMaxLength(500);
    }
}