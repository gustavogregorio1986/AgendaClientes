namespace AgendaClientes.Domain.Entidades;

public class Endereco
{
    public int Id { get; set; }

    public int ClienteId { get; set; } // Chave estrangeira se virar tabela separada

    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;

    public Cliente? Cliente { get; set; }
}