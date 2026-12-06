using System.Net;
using System.Text.Json;

namespace FundacaoManager.Infraestrutura;

public static class RespostaHttp
{
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static async Task EnviarJson(HttpListenerResponse resposta, int statusCode, object dados)
    {
        byte[] conteudo = JsonSerializer.SerializeToUtf8Bytes(
            dados, JsonOptions
        );

        resposta.StatusCode = statusCode;
        resposta.ContentType = "application/json; charset=utf-8";
        resposta.ContentLength64 = conteudo.Length;

        await resposta.OutputStream.WriteAsync(conteudo);
    }
}