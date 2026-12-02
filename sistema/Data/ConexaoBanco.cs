using MySqlConnector;

namespace ClinicaVeterinaria.Data;

// Lê a string de conexão do appsettings.json e devolve conexões abertas com o MySQL.
public class ConexaoBanco
{
    private readonly string _stringConexao;

    public ConexaoBanco(IConfiguration configuracao)
    {
        _stringConexao = configuracao.GetConnectionString("ClinicaVet")
            ?? throw new InvalidOperationException(
                "A string de conexão 'ClinicaVet' não foi encontrada no appsettings.json.");
    }

    public async Task<MySqlConnection> AbrirConexaoAsync()
    {
        var conexao = new MySqlConnection(_stringConexao);
        await conexao.OpenAsync();
        return conexao;
    }
}
