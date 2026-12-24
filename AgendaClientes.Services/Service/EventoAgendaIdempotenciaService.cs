using System;
using System.Threading;
using System.Threading.Tasks;
using AgendaClientes.Domain.Entities;
using AgendaClientes.Domain.Enum;
using AgendaClientes.Domain.Eventos;
using AgendaClientes.Repository.Interfaces;
using AgendaClientes.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgendaClientes.Services;

public class EventoAgendaIdempotenciaService : IEventoAgendaIdempotenciaService
{
    private readonly IEventoAgendaProcessadoRepository _repository;

    public EventoAgendaIdempotenciaService(IEventoAgendaProcessadoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> TentarRegistrarEventoAsync(
     Guid eventoId,
     int agendamentoId,
     int tipoEvento,
     DateTime ocorridoEmUtc,
     string? motivoCancelamento = null,
     CancellationToken ct = default)
    {
        if (await _repository.ExistePorEventoIdAsync(eventoId, ct))
            return false;

        var registro = EventoAgendaProcessado.Criar(
            eventoId,
            agendamentoId,
            (TipoEventoAgenda)tipoEvento,
            ocorridoEmUtc,
            DateTime.UtcNow,
            motivoCancelamento);

        try
        {
            await _repository.AdicionarAsync(registro, ct);
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }
}