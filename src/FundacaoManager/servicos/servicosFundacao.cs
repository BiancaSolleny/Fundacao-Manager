using FundacaoManager.Models;
using FundacaoManager.Repositories;
using FundacaoManager.Validators;
using Microsoft.Data.Sqlite;

namespace FundacaoManager.Services;

public class FundacaoService
{
    private readonly IFundacaoRepositorio _repository;

    public FundacaoService(IFundacaoRepositorio repository)
    {
        _repository = repository;
    }

    public Fundacao Cadastrar(Fundacao fundacao)
    {
        NormalizarDados(fundacao);

        FundacaoValidator.Validar(fundacao);

        Fundacao? existente = 
            _repository.BuscarPorCnpj(fundacao.Cnpj);

        if (existente != null)
        {
            throw new InvalidOperationException(
                "Já existe uma fundação cadastrada com este CNPJ."
            );
        }

        try
        {
            fundacao.Id = _repository.Cadastrar(fundacao);
        }
        catch (SqliteException ex)
            when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new InvalidOperationException(
                "Já existe uma fundação cadastrada com este CNPJ.",
                ex
            );
        }

        return fundacao;
    }

    public Fundacao BuscarPorCnpj(string cnpj)
    {
        cnpj = CnpjValidator.Normalizar(cnpj);

        Fundacao? fundacao = 
            _repository.BuscarPorCnpj(cnpj);

        if (fundacao == null)
        {
            throw new KeyNotFoundException(
                "Fundação não encontrada"
            );
        }

        return fundacao;
    }

    public List<Fundacao> Listar()
    {
        return _repository.Listar();
    }

    public Fundacao Atualizar(int id, Fundacao fundacao)
    {
        Fundacao? existente = _repository.BuscarPorId(id);

        if (existente == null)
        {
            throw new KeyNotFoundException(
                "Fundação não encontrada"
            );
        }

        fundacao.Id = id;

        NormalizarDados(fundacao);

        FundacaoValidator.Validar(fundacao);

        Fundacao? mesmoCnpj =
            _repository.BuscarPorCnpj(fundacao.Cnpj);

        if (mesmoCnpj != null && mesmoCnpj.Id != id)
        {
            throw new InvalidOperationException(
                "Já existe outra fundação com este CNPJ."
            );
        }

        try
        {
            if (!_repository.Atualizar(fundacao))
            {
                throw new KeyNotFoundException(
                    "Fundação não encontrada"
                );
            }
        }
        catch (SqliteException ex)
            when (ex.SqliteExtendedErrorCode == 2067)
        {
            throw new InvalidOperationException(
                "Já existe outra fundação com este CNPJ.",
                ex
            );
        }

        return fundacao;
    }

    public void Excluir(int id)
    {
        if (!_repository.Excluir(id))
        {
            throw new KeyNotFoundException(
                "Fundação não encontrada"
            );
        }
    }

    private static void NormalizarDados(Fundacao fundacao)
    {
        fundacao.Nome = fundacao.Nome?.Trim() ?? "";

        fundacao.Cnpj =
            CnpjValidator.Normalizar(fundacao.Cnpj);

        fundacao.Email = fundacao.Email?.Trim() ?? "";

        fundacao.Telefone = fundacao.Telefone?.Trim() ?? "";

        fundacao.Instituicao = 
            fundacao.Instituicao?.Trim() ?? "";
    }
}
