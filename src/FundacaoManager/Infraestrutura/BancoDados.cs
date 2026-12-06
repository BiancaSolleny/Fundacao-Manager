using Microsoft.Data.Sqlite;
namespace FundacaoManager.Infraestrutura;

public class BancoDados
{
    private readonly string _connectionString;

    public BancoDados(string caminhoBanco)
    {
        _connectionString = $"Data Source={caminhoBanco}";
    }

    public SqliteConnection CriarConexao()
    {
        return new SqliteConnection(_connectionString);
    }

    public void Inicializar()
    {
        using var conexao = CriarConexao();
        conexao.Open();
        using var comando = conexao.CreateCommand();

        comando.CommandText = @"
            CREATE TABLE IF NOT EXISTS fundacoes (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                nome TEXT NOT NULL,
                cnpj TEXT NOT NULL UNIQUE,
                email TEXT NOT NULL,
                telefone TEXT NOT NULL,
                instituicao TEXT NOT NULL
            );
        ";

        comando.ExecuteNonQuery();
    }
}