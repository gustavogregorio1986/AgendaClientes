namespace AgendaClientes.Domain.Entidades;

public class Telefone
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public string Numero { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty; // Ex.: Celular, Fixo, WhatsApp

    public Cliente? Cliente { get; set; }
}