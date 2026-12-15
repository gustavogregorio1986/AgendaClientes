using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AgendaClientes.Service.Gemini;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClientes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GeminiController : ControllerBase
{
    private readonly IGeminiService _geminiService;

    public GeminiController(IGeminiService geminiService)
    {
        _geminiService = geminiService;
    }

    [HttpPost("perguntar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Perguntar(
        [FromBody] GeminiPromptRequest request,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest(new { mensagem = "O campo 'prompt' é obrigatório." });

        try
        {
            var resposta = await _geminiService.GerarRespostaAsync(request.Prompt.Trim(), cancellationToken);
            return Ok(new { resposta });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { mensagem = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new
            {
                mensagem = "Falha ao consultar o serviço do Gemini.",
                detalhe = ex.Message
            });
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(StatusCodes.Status504GatewayTimeout, new { mensagem = "A consulta ao Gemini demorou mais que o esperado." });
        }
    }
}

public sealed class GeminiPromptRequest
{
    public string Prompt { get; set; } = string.Empty;
}