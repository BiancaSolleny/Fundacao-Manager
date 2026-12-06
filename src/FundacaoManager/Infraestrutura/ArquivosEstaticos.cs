using System.Net;

namespace FundacaoManager.Infraestrutura;

public static class ArquivosEstaticos
{
    public static async Task<bool> Enviar(
        HttpListenerContext contexto)
    {
        if (contexto.Request.HttpMethod != "GET")
        {
            return false;
        }

        string caminho =
            contexto.Request.Url?.AbsolutePath ?? "/";

        string? arquivo = caminho switch
        {
            "/" => "index.html",
            "/index.html" => "index.html",
            "/styles.css" => "styles.css",
            "/app.js" => "app.js",
            _ => null
        };

        if (arquivo == null)
        {
            return false;
        }

        string caminhoArquivo = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            arquivo
        );

        if (!File.Exists(caminhoArquivo))
        {
            return false;
        }

        byte[] conteudo =
            await File.ReadAllBytesAsync(caminhoArquivo);

        string tipo = Path.GetExtension(arquivo) switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "text/javascript; charset=utf-8",
            _ => "application/octet-stream"
        };

        contexto.Response.StatusCode = 200;
        contexto.Response.ContentType = tipo;
        contexto.Response.ContentLength64 = conteudo.Length;

        await contexto.Response.OutputStream.WriteAsync(conteudo);

        return true;
    }
}