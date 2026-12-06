using FundacaoManager.Modelos;
using FundacaoManager.Repositorios;
using FundacaoManager.Validacao;
using Microsoft.Data.Sqlite;

namespace FundacaoManager.Servicos;

public class FundacaoServico
{
    private readonly IFundacaoRepositorio _repositorio;

    public FundacaoServico(IFundacaoRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public Fundacao Cadastrar(Fundacao fundacao)
    {
        NormalizarDados(fundacao);

        ValidadorFundacao.Validar(fundacao);

        Fundacao? existente = 
            _repositorio.BuscarPorCnpj(fundacao.Cnpj);

        if (existente != null)
        {
            throw new InvalidOperationException(
                "Ja existe uma fundacao cadastrada com este CNPJ."
            );
        }

        try
        {
            fundacao.Id = _repositorio.Cadastrar(fundacao);
        }
        catch (SqliteException ex)
            when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new InvalidOperationException(
                "Ja existe uma fundacao cadastrada com este CNPJ.",
                ex
            );
        }

        return fundacao;
    }

    public Fundacao BuscarPorCnpj(string cnpj)
    {
        cnpj = ValidadorCNPJ.Normalizar(cnpj);

        Fundacao? fundacao = 
            _repositorio.BuscarPorCnpj(cnpj);

        if (fundacao == null)
        {
            throw new KeyNotFoundException(
                "Fundacao nao encontrada"
            );
        }

        return fundacao;
    }

    public List<Fundacao> Listar()
    {
        return _repositorio.Listar();
    }

    public Fundacao Atualizar(int id, Fundacao fundacao)
    {
        Fundacao? existente = _repositorio.BuscarPorId(id);

        if (existente == null)
        {
            throw new KeyNotFoundException(
                "Fundacao nao encontrada"
            );
        }

        fundacao.Id = id;

        NormalizarDados(fundacao);

        ValidadorFundacao.Validar(fundacao);

        Fundacao? mesmoCnpj =
            _repositorio.BuscarPorCnpj(fundacao.Cnpj);

        if (mesmoCnpj != null && mesmoCnpj.Id != id)
        {
            throw new InvalidOperationException(
                "Ja existe outra fundacao com este CNPJ."
            );
        }

        try
        {
            if (!_repositorio.Atualizar(fundacao))
            {
                throw new KeyNotFoundException(
                    "Fundacao nao encontrada"
                );
            }
        }
        catch (SqliteException ex)
            when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new InvalidOperationException(
                "Ja existe outra fundacao com este CNPJ.",
                ex
            );
        }

        return fundacao;
    }

    public void Excluir(int id)
    {
        if (!_repositorio.Excluir(id))
        {
            throw new KeyNotFoundException(
                "Fundacao nao encontrada"
            );
        }
    }

    private static void NormalizarDados(Fundacao fundacao)
    {
        fundacao.Nome = fundacao.Nome?.Trim() ?? "";

        fundacao.Cnpj =
            ValidadorCNPJ.Normalizar(fundacao.Cnpj);

        fundacao.Email = fundacao.Email?.Trim() ?? "";

        fundacao.Telefone = fundacao.Telefone?.Trim() ?? "";

        fundacao.Instituicao = 
            fundacao.Instituicao?.Trim() ?? "";
    }
}
