using FundacaoManager.Services;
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
FundacaoService service = new FundacaoService(repository);

//apagar depois

Fundacao teste = new Fundacao
{
    Nome = "Fundação Teste",
    Cnpj = "11.222.333/0001-81",
    Email = "contato@example.org",
    Telefone = "(31) 3333-4444",
    Instituicao = "Universidade Federal de Viçosa"
};

int? idTeste = null;

// Teste 1: Cadastro válido
try
{
    Fundacao cadastrada = service.Cadastrar(teste);

    idTeste = cadastrada.Id;

    Console.WriteLine(
        $"Cadastro realizado! ID: {cadastrada.Id}"
    );
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

// Teste 2: CNPJ duplicado
try
{
    teste.Cnpj = "11222333000181";

    service.Cadastrar(teste);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Teste de duplicidade: {ex.Message}");
}

// Teste 3: Consulta com pontuação
try
{
    Fundacao encontrada =
        service.BuscarPorCnpj("11.222.333/0001-81");

    Console.WriteLine(
        $"Consulta realizada: {encontrada.Nome}"
    );
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

// Teste 4: CNPJ inválido
try
{
    teste.Cnpj = "123";

    service.Cadastrar(teste);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Teste de validação: {ex.Message}");
}

// Teste 5: Exclusão do registro de teste
if (idTeste.HasValue)
{
    service.Excluir(idTeste.Value);

    Console.WriteLine("Registro de teste excluído.");
}

// Teste 6: Fundação inexistente
try
{
    service.BuscarPorCnpj("00000000000000");
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine($"Teste de consulta: {ex.Message}");
}
//ate aq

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