using System.Net;
using System.Text.Json;
using FundacaoManager.Modelos;
using FundacaoManager.Servicos;
using FundacaoManager.Infraestrutura;

namespace FundacaoManager.Controladores;

public class FundacaoControlador
{
    private readonly FundacaoServico _service;
    private const string RotaBase = "/api/fundacoes";
    public FundacaoControlador(FundacaoServico service)
    {
        _service = service;
    }
    public async Task Processar(HttpListenerContext contexto)
    {
        string metodo = contexto.Request.HttpMethod;

        string caminho = contexto.Request.Url?
            .AbsolutePath.TrimEnd('/') ?? "";

        try
        {
            if (metodo == "GET" && caminho == RotaBase)
            {
                await Listar(contexto);
            }
            else if (metodo == "GET" &&
                     caminho.StartsWith(RotaBase + "/cnpj/"))
            {
                string cnpj = Uri.UnescapeDataString(
                    caminho.Substring((RotaBase + "/cnpj/").Length)
                );

                await BuscarPorCnpj(contexto, cnpj);
            }
            else if (metodo == "POST" && caminho == RotaBase)
            {
                await Cadastrar(contexto);
            }
            else if (caminho.StartsWith(RotaBase + "/") &&
                     int.TryParse(
                         caminho.Substring((RotaBase + "/").Length),
                         out int id))
            {
                if (metodo == "PUT")
                {
                    await Atualizar(contexto, id);
                }
                else if (metodo == "DELETE")
                {
                    await Excluir(contexto, id);
                }
                else
                {
                    await RespostaHttp.EnviarJson(
                        contexto.Response, 405,
                        new { mensagem = "Metodo nao permitido." }
                    );
                }
            }
            else
            {
                await RespostaHttp.EnviarJson(
                    contexto.Response, 404,
                    new { mensagem = "Rota nao encontrada." }
                );
            }
        }
        catch (JsonException)
        {
            await RespostaHttp.EnviarJson(
                contexto.Response, 400,
                new { mensagem = "JSON invalido." }
            );
        }
        catch (ArgumentException ex)
        {
            await RespostaHttp.EnviarJson(
                contexto.Response, 400,
                new { mensagem = ex.Message }
            );
        }
        catch (KeyNotFoundException ex)
        {
            await RespostaHttp.EnviarJson(
                contexto.Response, 404,
                new { mensagem = ex.Message }
            );
        }
        catch (InvalidOperationException ex)
        {
            await RespostaHttp.EnviarJson(
                contexto.Response, 409,
                new { mensagem = ex.Message }
            );
        }
    }

    private async Task Listar(HttpListenerContext contexto)
    {
        var fundacoes = _service.Listar();

        await RespostaHttp.EnviarJson(
            contexto.Response, 200, fundacoes
        );
    }

    private async Task BuscarPorCnpj(
        HttpListenerContext contexto, string cnpj)
    {
        Fundacao fundacao = _service.BuscarPorCnpj(cnpj);

        await RespostaHttp.EnviarJson(
            contexto.Response, 200, fundacao
        );
    }

    private async Task Cadastrar(HttpListenerContext contexto)
    {
        Fundacao fundacao = await LerFundacao(contexto.Request);

        Fundacao cadastrada = _service.Cadastrar(fundacao);

        await RespostaHttp.EnviarJson(
            contexto.Response, 201,
            new
            {
                mensagem = "Fundacao cadastrada com sucesso!",
                fundacao = cadastrada
            }
        );
    }

    private async Task Atualizar(
        HttpListenerContext contexto, int id)
    {
        Fundacao fundacao = await LerFundacao(contexto.Request);

        Fundacao atualizada = _service.Atualizar(id, fundacao);

        await RespostaHttp.EnviarJson(
            contexto.Response, 200,
            new
            {
                mensagem = "Fundacao atualizada com sucesso!",
                fundacao = atualizada
            }
        );
    }

    private async Task Excluir(
        HttpListenerContext contexto, int id)
    {
        _service.Excluir(id);

        await RespostaHttp.EnviarJson(
            contexto.Response, 200,
            new { mensagem = "Fundacao excluida com sucesso!" }
        );
    }

    private static async Task<Fundacao> LerFundacao(
        HttpListenerRequest request)
    {
        Fundacao? fundacao =
            await JsonSerializer.DeserializeAsync<Fundacao>(
                request.InputStream,
                RespostaHttp.JsonOptions
            );

        return fundacao ?? throw new ArgumentException(
            "Os dados da fundacao sao obrigatorios."
        );
    }
}
