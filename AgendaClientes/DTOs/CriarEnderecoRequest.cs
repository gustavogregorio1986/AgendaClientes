namespace AgendaClientes.API.DTOs; // ou AgendaClientes.Application.DTOs

public class CriarEnderecoRequest
{
    public int ClienteId { get; set; }
    public string Cep { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
}