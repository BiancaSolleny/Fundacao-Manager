using Microsoft.Data.Sqlite;
using FundacaoManager.Modelos;
using FundacaoManager.Infraestrutura;

namespace FundacaoManager.Repositorios;

public class FundacaoRepositorio : IFundacaoRepositorio
{
    private readonly BancoDados _bancodados;

    public FundacaoRepositorio(BancoDados bancodados)
    {
        _bancodados = bancodados;
    }

    public int Cadastrar(Fundacao fundacao)
    {
        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            INSERT INTO fundacoes
                (nome, cnpj, email, telefone, instituicao)
            VALUES
                (@nome, @cnpj, @email, @telefone, @instituicao)
            RETURNING id;
        ";

        AdicionarParametros(comando, fundacao);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    public Fundacao? BuscarPorCnpj(string cnpj)
    {
        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            SELECT id, nome, cnpj, email, telefone, instituicao
            FROM fundacoes
            WHERE cnpj = @cnpj;
        ";

        comando.Parameters.AddWithValue("@cnpj", cnpj);

        using var leitor = comando.ExecuteReader();

        return leitor.Read() ? MapearFundacao(leitor) : null;
    }

    public Fundacao? BuscarPorId(int id)
    {
        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            SELECT id, nome, cnpj, email, telefone, instituicao
            FROM fundacoes
            WHERE id = @id;
        ";

        comando.Parameters.AddWithValue("@id", id);

        using var leitor = comando.ExecuteReader();

        return leitor.Read() ? MapearFundacao(leitor) : null;
    }

    public List<Fundacao> Listar()
    {
        List<Fundacao> fundacoes = new();

        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            SELECT id, nome, cnpj, email, telefone, instituicao
            FROM fundacoes
            ORDER BY nome, id;
        ";

        using var leitor = comando.ExecuteReader();

        while (leitor.Read())
        {
            fundacoes.Add(MapearFundacao(leitor));
        }

        return fundacoes;
    }

    public bool Atualizar(Fundacao fundacao)
    {
        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            UPDATE fundacoes
            SET nome = @nome,
                cnpj = @cnpj,
                email = @email,
                telefone = @telefone,
                instituicao = @instituicao
            WHERE id = @id;
        ";

        AdicionarParametros(comando, fundacao);

        comando.Parameters.AddWithValue("@id", fundacao.Id);

        return comando.ExecuteNonQuery() > 0;
    }

    public bool Excluir(int id)
    {
        using var conexao = _bancodados.CriarConexao();
        conexao.Open();

        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            DELETE FROM fundacoes
            WHERE id = @id;
        ";

        comando.Parameters.AddWithValue("@id", id);

        return comando.ExecuteNonQuery() > 0;
    }

    private static void AdicionarParametros(
        SqliteCommand comando,
        Fundacao fundacao)
    {
        comando.Parameters.AddWithValue("@nome", fundacao.Nome);
        comando.Parameters.AddWithValue("@cnpj", fundacao.Cnpj);
        comando.Parameters.AddWithValue("@email", fundacao.Email);
        comando.Parameters.AddWithValue("@telefone", fundacao.Telefone);
        comando.Parameters.AddWithValue("@instituicao", fundacao.Instituicao);
    }

    private static Fundacao MapearFundacao(SqliteDataReader leitor)
    {
        return new Fundacao
        {
            Id = leitor.GetInt32(0),
            Nome = leitor.GetString(1),
            Cnpj = leitor.GetString(2),
            Email = leitor.GetString(3),
            Telefone = leitor.GetString(4),
            Instituicao = leitor.GetString(5)
        };
    }
}