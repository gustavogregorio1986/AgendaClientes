namespace AgendaClientes.Domain.Entidades;

public class Cliente
{
    public int Id { get; set; }

    public string NomeCliente { get; set; } = string.Empty;

    public string EmailCliente { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string Observacao { get; set; } = string.Empty;

    public Endereco? Endereco { get; set; }

    public List<Telefone> ListaTel { get; set; } = new();
}