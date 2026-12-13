using AgendaClientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AgendaClientes.Infrastructure.Data.Configurations;

public sealed class BloqueioAgendaDataConfiguration : IEntityTypeConfiguration<BloqueioAgendaData>
{
    public void Configure(EntityTypeBuilder<BloqueioAgendaData> builder)
    {
        builder.ToTable("BloqueiosAgendaData");
        builder.HasKey(x => x.Id);

        var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
            d => d.ToDateTime(TimeOnly.MinValue),
            dt => DateOnly.FromDateTime(dt));

        var nullableTimeOnlyConverter = new ValueConverter<TimeOnly?, TimeSpan?>(
            t => t.HasValue ? t.Value.ToTimeSpan() : null,
            ts => ts.HasValue ? TimeOnly.FromTimeSpan(ts.Value) : null);

        builder.Property(x => x.Data)
            .HasConversion(dateOnlyConverter)
            .HasColumnType("date")
            .IsRequired();

        builder.HasIndex(x => x.Data);

        builder.Property(x => x.Motivo)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.DiaInteiro)
            .IsRequired();

        builder.Property(x => x.HoraInicio)
            .HasConversion(nullableTimeOnlyConverter)
            .HasColumnType("time");

        builder.Property(x => x.HoraFim)
            .HasConversion(nullableTimeOnlyConverter)
            .HasColumnType("time");
    }
}