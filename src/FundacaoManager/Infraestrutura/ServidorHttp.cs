using System.Net;
using FundacaoManager.Controladores;

namespace FundacaoManager.Infraestrutura;

public class ServidorHttp
{
    private readonly HttpListener _listener;
    private readonly FundacaoControlador _controller;

    public ServidorHttp(
        string endereco,
        FundacaoControlador controller)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add(endereco);

        _controller = controller;
    }

    public async Task Iniciar()
    {
        _listener.Start();

        Console.WriteLine("Servidor iniciado!");

        foreach (string endereco in _listener.Prefixes)
        {
            Console.WriteLine($"Acesse {endereco}");
        }

        while (_listener.IsListening)
        {
            HttpListenerContext contexto =
                await _listener.GetContextAsync();

            await ProcessarRequisicao(contexto);
        }
    }

    private async Task ProcessarRequisicao(
        HttpListenerContext contexto)
    {
        try
        {
            string caminho =
                contexto.Request.Url?.AbsolutePath ?? "/";

            Console.WriteLine(
                $"{contexto.Request.HttpMethod} {caminho}"
            );

            if (caminho == "/api/fundacoes" ||
                caminho.StartsWith("/api/fundacoes/"))
            {
                await _controller.Processar(contexto);
            }
            else if (await ArquivosEstaticos.Enviar(contexto))
            {
                return;
            }
            else
            {
                await RespostaHttp.EnviarJson(
                    contexto.Response, 404,
                    new { mensagem = "Rota nao encontrada." }
                );
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro interno: {ex.Message}");

            try
            {
                await RespostaHttp.EnviarJson(
                    contexto.Response, 500,
                    new { mensagem = "Erro interno do servidor." }
                );
            }
            catch (Exception)
            {
                // A conexão pode ter sido encerrada pelo cliente.
            }
        }
        finally
        {
            contexto.Response.Close();
        }
    }
}