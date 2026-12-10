namespace AgendaClientes.API.DTOs;

public class AtualizarEnderecoRequest
{
    public string Cep { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
}