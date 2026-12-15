using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AgendaClientes.Service.Gemini;

public sealed class GeminiContent
{
    [JsonPropertyName("parts")]
    public List<GeminiPart> Parts { get; set; } = new();
}