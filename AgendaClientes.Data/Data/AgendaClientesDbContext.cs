using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Eventos;
using AgendaClientes.Infrastructure.Persistence.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;

namespace AgendaClientes.Infrastructure.Data;

public class AgendaClientesDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AgendaClientesDbContext(
        DbContextOptions<AgendaClientesDbContext> options,
        IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Endereco> Enderecos => Set<Endereco>();
    public DbSet<Telefone> Telefones => Set<Telefone>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<EventoAgendaProcessado> EventosAgendaProcessados => Set<EventoAgendaProcessado>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();

    public DbSet<ConfiguracaoAgendaDia> ConfiguracoesAgendaDia => Set<ConfiguracaoAgendaDia>();
    public DbSet<BloqueioAgendaData> BloqueiosAgendaData => Set<BloqueioAgendaData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // OBRIGATÓRIO: configura as tabelas do Identity (AspNetUsers, AspNetRoles, etc.)
        base.OnModelCreating(modelBuilder);

        // Aplica as suas configurações das entidades de domínio (IEntityTypeConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgendaClientesDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e =>
                e.Entity is not AuditLog &&
                e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        if (entries.Count == 0)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? user?.FindFirstValue("sub");
        var userName = user?.Identity?.Name
                    ?? user?.FindFirstValue(ClaimTypes.Email);
        var correlationId = Activity.Current?.Id;
        var now = DateTimeOffset.UtcNow;

        var pendingAddedLogs = new List<(EntityEntry Entry, AuditLog Log)>();
        var immediateLogs = new List<AuditLog>();

        foreach (var entry in entries)
        {
            // Ignora tabelas internas do Identity se você quiser auditar só suas entidades de negócio
            if (entry.Metadata.ClrType.Namespace?.StartsWith("Microsoft.AspNetCore.Identity") == true)
            {
                continue;
            }

            var entityName = entry.Metadata.ClrType.Name;
            var entityId = ObterChavePrimaria(entry);

            switch (entry.State)
            {
                case EntityState.Added:
                    {
                        var newValues = entry.Properties
                            .ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);

                        var log = new AuditLog
                        {
                            OccurredAtUtc = now,
                            UserId = userId,
                            UserName = userName,
                            Action = "Criado",
                            EntityName = entityName,
                            EntityId = entityId,
                            OldValuesJson = null,
                            NewValuesJson = JsonSerializer.Serialize(newValues),
                            CorrelationId = correlationId
                        };

                        pendingAddedLogs.Add((entry, log));
                        break;
                    }

                case EntityState.Modified:
                    {
                        var modifiedProps = entry.Properties.Where(p => p.IsModified).ToList();
                        if (modifiedProps.Count == 0)
                        {
                            break;
                        }

                        var oldValues = modifiedProps.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);
                        var newValues = modifiedProps.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);

                        immediateLogs.Add(new AuditLog
                        {
                            OccurredAtUtc = now,
                            UserId = userId,
                            UserName = userName,
                            Action = "Atualizado",
                            EntityName = entityName,
                            EntityId = entityId,
                            OldValuesJson = JsonSerializer.Serialize(oldValues),
                            NewValuesJson = JsonSerializer.Serialize(newValues),
                            CorrelationId = correlationId
                        });
                        break;
                    }

                case EntityState.Deleted:
                    {
                        var oldValues = entry.Properties
                            .ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);

                        immediateLogs.Add(new AuditLog
                        {
                            OccurredAtUtc = now,
                            UserId = userId,
                            UserName = userName,
                            Action = "Removido",
                            EntityName = entityName,
                            EntityId = entityId,
                            OldValuesJson = JsonSerializer.Serialize(oldValues),
                            NewValuesJson = null,
                            CorrelationId = correlationId
                        });
                        break;
                    }
            }
        }

        if (immediateLogs.Count > 0)
        {
            await AuditLogs.AddRangeAsync(immediateLogs, cancellationToken);
        }

        // Salva as alterações principais primeiro (assim IDs gerados pelo banco já existem)
        var result = await base.SaveChangesAsync(cancellationToken);

        if (pendingAddedLogs.Count > 0)
        {
            foreach (var (entry, log) in pendingAddedLogs)
            {
                log.EntityId = ObterChavePrimaria(entry);
            }

            await AuditLogs.AddRangeAsync(pendingAddedLogs.Select(x => x.Log), cancellationToken);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private static string ObterChavePrimaria(EntityEntry entry)
    {
        var keyProps = entry.Properties.Where(p => p.Metadata.IsPrimaryKey()).ToList();
        if (keyProps.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(",", keyProps.Select(p => p.CurrentValue ?? p.OriginalValue));
    }
}