

namespace AgendaClientes.Services.Dtos
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public string EmailCliente { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string? Observacao { get; set; }
        public EnderecoDto? Endereco { get; set; }
        public List<TelefoneDto> Telefones { get; set; } = new List<TelefoneDto>();
    }
}
