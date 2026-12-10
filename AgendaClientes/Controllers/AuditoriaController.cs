using AgendaClientes.Domain.Entidades;
using AgendaClientes.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AuditoriaController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditoriaController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    // GET: api/auditoria/entidade?entityName=Cliente&entityId=2
    [HttpGet("entidade")]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> ObterPorEntidade(
        [FromQuery] string entityName,
        [FromQuery] string entityId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(entityName) || string.IsNullOrWhiteSpace(entityId))
        {
            return BadRequest("Os parâmetros entityName e entityId são obrigatórios.");
        }

        var logs = await _auditService.GetEntityHistoryAsync(
            entityName.Trim(),
            entityId.Trim(),
            cancellationToken);

        return Ok(logs);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> ObterTodos(
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        if (take <= 0 || take > 1000)
        {
            return BadRequest("O parâmetro take deve estar entre 1 e 1000.");
        }

        var logs = await _auditService.GetAllAsync(take, cancellationToken);
        return Ok(logs);
    }

    // GET: api/auditoria/consultar?userId=...&entityName=Cliente
    [HttpGet("consultar")]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> Consultar(
        [FromQuery] string? userId,
        [FromQuery] string? entityName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(entityName))
        {
            return BadRequest("Informe pelo menos userId ou entityName.");
        }

        IReadOnlyList<AuditLog> resultado;

        if (!string.IsNullOrWhiteSpace(userId))
        {
            var porUsuario = await _auditService.GetUserHistoryAsync(userId.Trim(), cancellationToken);
            resultado = string.IsNullOrWhiteSpace(entityName)
                ? porUsuario
                : porUsuario
                    .Where(x => string.Equals(x.EntityName, entityName.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
        }
        else
        {
            // Se só foi informado entityName, filtra no repositório/serviço ou por entidade
            resultado = Array.Empty<AuditLog>();
        }

        return Ok(resultado);
    }

    // GET: api/auditoria/usuario/{userId}
    [HttpGet("usuario/{userId}")]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> ObterPorUsuario(
        [FromRoute] string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest("O parâmetro userId é obrigatório.");
        }

        var logs = await _auditService.GetUserHistoryAsync(
            userId.Trim(),
            cancellationToken);

        return Ok(logs);
    }
}