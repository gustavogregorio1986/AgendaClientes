using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Repositories.Interface;
using AgendaClientes.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;

namespace AgendaClientes.Application.Services;

public sealed class AuditService : IAuditService
{
    private const int DefaultTake = 50;
    private readonly IAuditLogRepository _repository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(
        IAuditLogRepository repository,
        IHttpContextAccessor httpContextAccessor)
    {
        _repository = repository;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task RecordCustomEventAsync(
        string action,
        string entityName,
        string entityId,
        object? oldValues = null,
        object? newValues = null,
        CancellationToken cancellationToken = default)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? user?.FindFirstValue("sub");
        var userName = user?.Identity?.Name
                    ?? user?.FindFirstValue(ClaimTypes.Email);

        var log = new AuditLog
        {
            OccurredAtUtc = DateTimeOffset.UtcNow,
            UserId = userId,
            UserName = userName,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValuesJson = oldValues is null ? null : JsonSerializer.Serialize(oldValues),
            NewValuesJson = newValues is null ? null : JsonSerializer.Serialize(newValues),
            CorrelationId = Activity.Current?.Id
        };

        await _repository.AddAsync(log, cancellationToken);
    }

    public Task<IReadOnlyList<AuditLog>> GetAllAsync(
    int take = 100,
    CancellationToken cancellationToken = default)
    {
        return _repository.GetAllAsync(take, cancellationToken);
    }

    public Task<IReadOnlyList<AuditLog>> GetEntityHistoryAsync(
        string entityName,
        string entityId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByEntityAsync(entityName, entityId, cancellationToken);
    }

    public Task<IReadOnlyList<AuditLog>> GetUserHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return _repository.GetByUserAsync(userId, DefaultTake, cancellationToken);
    }
}