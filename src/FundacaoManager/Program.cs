using FundacaoManager.Infraestrutura;
using FundacaoManager.Repositorios;
using FundacaoManager.Servicos;
using FundacaoManager.Controladores;

string pastaDados = Path.Combine(
    AppContext.BaseDirectory, "data"
);

Directory.CreateDirectory(pastaDados);

string caminhoBanco = Path.Combine(
    pastaDados, "fundacoes.db"
);

BancoDados bancodados = new BancoDados(caminhoBanco);

bancodados.Inicializar();

Console.WriteLine(
    "Banco de dados inicializado com sucesso!"
);

IFundacaoRepositorio repository =
    new FundacaoRepositorio(bancodados);

FundacaoServico service =
    new FundacaoServico(repository);

FundacaoControlador controller =
    new FundacaoControlador(service);

ServidorHttp servidor = new ServidorHttp(
    "http://localhost:8080/",
    controller
);

await servidor.Iniciar();
