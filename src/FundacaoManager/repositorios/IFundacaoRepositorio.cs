using FundacaoManager.Modelos;

namespace FundacaoManager.Repositorios;

public interface IFundacaoRepositorio
{
    int Cadastrar(Fundacao fundacao);
    Fundacao? BuscarPorCnpj(string cnpj);
    Fundacao? BuscarPorId(int id);
    List<Fundacao> Listar();
    bool Atualizar(Fundacao fundacao);
    bool Excluir(int id);
}