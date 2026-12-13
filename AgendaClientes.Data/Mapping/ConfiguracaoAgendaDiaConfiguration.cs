using AgendaClientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AgendaClientes.Infrastructure.Data.Configurations;

public sealed class ConfiguracaoAgendaDiaConfiguration : IEntityTypeConfiguration<ConfiguracaoAgendaDia>
{
    public void Configure(EntityTypeBuilder<ConfiguracaoAgendaDia> builder)
    {
        builder.ToTable("ConfiguracoesAgendaDia");
        builder.HasKey(x => x.Id);

        var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
            t => t.ToTimeSpan(),
            ts => TimeOnly.FromTimeSpan(ts));

        var nullableTimeOnlyConverter = new ValueConverter<TimeOnly?, TimeSpan?>(
            t => t.HasValue ? t.Value.ToTimeSpan() : null,
            ts => ts.HasValue ? TimeOnly.FromTimeSpan(ts.Value) : null);

        builder.Property(x => x.DiaSemana)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => x.DiaSemana)
            .IsUnique();

        builder.Property(x => x.AtendeNoDia)
            .IsRequired();

        builder.Property(x => x.HoraAbertura)
            .HasConversion(timeOnlyConverter)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.HoraFechamento)
            .HasConversion(timeOnlyConverter)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.InicioAlmoco)
            .HasConversion(nullableTimeOnlyConverter)
            .HasColumnType("time");

        builder.Property(x => x.FimAlmoco)
            .HasConversion(nullableTimeOnlyConverter)
            .HasColumnType("time");

        builder.HasCheckConstraint(
            "CK_ConfiguracoesAgendaDia_AlmocoValido",
            "([InicioAlmoco] IS NULL AND [FimAlmoco] IS NULL) OR ([InicioAlmoco] IS NOT NULL AND [FimAlmoco] IS NOT NULL AND [FimAlmoco] > [InicioAlmoco])");
    }
}