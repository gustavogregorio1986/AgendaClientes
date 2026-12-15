namespace AgendaClientes.Service.Gemini;

public interface IGeminiService
{
    Task<string> GerarRespostaAsync(string prompt, CancellationToken cancellationToken = default);
}