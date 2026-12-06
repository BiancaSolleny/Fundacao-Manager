using FundacaoManager.Models;
using FundacaoManager.Repositories;
using System.Net;
using System.Text;
using FundacaoManager.Infrastructure;

string pastaDados = Path.Combine(AppContext.BaseDirectory, "data");

Directory.CreateDirectory(pastaDados);

string caminhoBanco = Path.Combine(pastaDados, "fundacoes.db");

Database database = new Database(caminhoBanco);

database.Inicializar();

Console.WriteLine("Banco de dados inicializado com sucesso!");

IFundacaoRepositorio repository = new FundacaoRepositorio(database);

HttpListener servidor = new HttpListener();

servidor.Prefixes.Add("http://localhost:8080/");
servidor.Start();

Console.WriteLine("Servidor iniciado!");
Console.WriteLine("Acesse http://localhost:8080/");

while (true)
{
    HttpListenerContext contexto = servidor.GetContext();

    string mensagem = "Fundacao Manager funcionando!";

    byte[] dados = Encoding.UTF8.GetBytes(mensagem);

    contexto.Response.ContentType = "text/plain; charset=utf-8";
    contexto.Response.ContentLength64 = dados.Length;

    contexto.Response.OutputStream.Write(dados, 0, dados.Length);

    contexto.Response.Close();
}