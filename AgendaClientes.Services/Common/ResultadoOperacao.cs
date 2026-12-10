namespace Service.Common;

public class ResultadoOperacao<T>
{
    public bool Sucesso { get; init; }
    public string? Erro { get; init; }
    public int StatusCode { get; init; }
    public T? Dados { get; init; }

    public static ResultadoOperacao<T> Ok(T dados, int statusCode = 200)
    {
        return new ResultadoOperacao<T>
        {
            Sucesso = true,
            Erro = null,
            StatusCode = statusCode,
            Dados = dados
        };
    }

    public static ResultadoOperacao<T> Falha(string erro, int statusCode = 400)
    {
        return new ResultadoOperacao<T>
        {
            Sucesso = false,
            Erro = erro,
            StatusCode = statusCode,
            Dados = default
        };
    }
}