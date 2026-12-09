using System.Text.Json;
using System.Text.Json.Serialization;

namespace AgendaClientes.Services.Service; // ou o namespace da pasta escolhida

public class ViaCepResponse
{
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Localidade { get; set; }
    public string? Uf { get; set; }

    [JsonPropertyName("erro")]
    [JsonConverter(typeof(ViaCepBoolStringConverter))]
    public bool Erro { get; set; }


}