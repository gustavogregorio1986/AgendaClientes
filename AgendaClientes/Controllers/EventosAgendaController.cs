using AgendaClientes.Repository.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // ou [Authorize(Roles = "Admin,Usuario")] se quiser liberar consulta
public class EventosAgendaController : ControllerBase
{
    private readonly IEventoAgendaProcessadoRepository _repository;

    public EventosAgendaController(IEventoAgendaProcessadoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("{eventoId:guid}/processado")]
    public async Task<IActionResult> FoiProcessado(Guid eventoId, CancellationToken ct)
    {
        var existe = await _repository.ExistePorEventoIdAsync(eventoId, ct);
        return Ok(new { eventoId, processado = existe });
    }
}