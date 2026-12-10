using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Data.Mapping
{
    using AgendaClientes.Domain.Entidades;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd(); // IDENTITY no SQL Server para int/long

            builder.Property(x => x.Action)
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(x => x.EntityName)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.Property(x => x.EntityId)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.UserId)
                   .HasMaxLength(100);

            builder.Property(x => x.UserName)
                   .HasMaxLength(150);

            builder.Property(x => x.CorrelationId)
                   .HasMaxLength(100);

            builder.Property(x => x.OldValuesJson)
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.NewValuesJson)
                   .HasColumnType("nvarchar(max)");

            // Índices para buscar histórico por entidade, usuário ou data
            builder.HasIndex(x => new { x.EntityName, x.EntityId });
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.OccurredAtUtc);
        }
    }
}
