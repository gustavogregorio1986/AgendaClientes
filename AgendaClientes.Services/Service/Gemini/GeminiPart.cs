using System.Text.Json.Serialization;

namespace AgendaClientes.Service.Gemini;

public sealed class GeminiPart
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}