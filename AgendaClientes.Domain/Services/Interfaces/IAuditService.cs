using AgendaClientes.Domain.Entidades;

namespace AgendaClientes.Domain.Services.Interfaces;

public interface IAuditService
{
    Task RecordCustomEventAsync(
        string action,
        string entityName,
        string entityId,
        object? oldValues = null,
        object? newValues = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuditLog>> GetEntityHistoryAsync(
        string entityName,
        string entityId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuditLog>> GetUserHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuditLog>> GetAllAsync(
        int take = 100,
        CancellationToken cancellationToken = default);
}