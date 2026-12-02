using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using MySqlConnector;

namespace ClinicaVeterinaria.Services;

// Regras de negócio dos agendamentos: listagem (JOIN) ordenada por ano e atualização da data.
public class RegraAgendamento
{
    private readonly ConexaoBanco _banco;

    public RegraAgendamento(ConexaoBanco banco)
    {
        _banco = banco;
    }

    // Lista agendamentos com todos os dados do pet e do tutor,
    // ordenados pelo ANO do agendamento (regra da prova).
    public async Task<List<ModeloAgendamentoCompleto>> ListarAsync()
    {
        const string sql = @"
            SELECT a.id_agendamento, a.dt_agendamento, a.hr_agendamento, a.ds_motivo,
                   p.id_pet, p.nm_pet, p.ds_especie, p.ds_raca, p.dt_nascimento,
                   t.id_tutor, t.nm_tutor, t.cd_cpf, t.ds_telefone, t.ds_email
            FROM tb_agendamentos a
            INNER JOIN tb_pets p    ON p.id_pet = a.id_pet
            INNER JOIN tb_tutores t ON t.id_tutor = p.id_tutor
            ORDER BY YEAR(a.dt_agendamento), a.id_agendamento";

        var lista = new List<ModeloAgendamentoCompleto>();

        await using var conexao = await _banco.AbrirConexaoAsync();
        await using var comando = new MySqlCommand(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            lista.Add(new ModeloAgendamentoCompleto
            {
                IdAgendamento = (int)leitor["id_agendamento"],
                Data = DateOnly.FromDateTime((DateTime)leitor["dt_agendamento"]),
                Hora = TimeOnly.FromTimeSpan((TimeSpan)leitor["hr_agendamento"]),
                Motivo = (string)leitor["ds_motivo"],
                IdPet = (int)leitor["id_pet"],
                NomePet = (string)leitor["nm_pet"],
                Especie = (string)leitor["ds_especie"],
                Raca = (string)leitor["ds_raca"],
                DataNascimentoPet = DateOnly.FromDateTime((DateTime)leitor["dt_nascimento"]),
                IdTutor = (int)leitor["id_tutor"],
                NomeTutor = (string)leitor["nm_tutor"],
                CpfTutor = (string)leitor["cd_cpf"],
                TelefoneTutor = (string)leitor["ds_telefone"],
                EmailTutor = (string)leitor["ds_email"]
            });
        }

        return lista;
    }

    // Atualiza a data de um agendamento. Retorna false se o agendamento não existir.
    public async Task<bool> AtualizarDataAsync(int id, DateOnly novaData)
    {
        const string sql = "UPDATE tb_agendamentos SET dt_agendamento = @data WHERE id_agendamento = @id";

        await using var conexao = await _banco.AbrirConexaoAsync();
        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@data", novaData.ToDateTime(TimeOnly.MinValue));
        comando.Parameters.AddWithValue("@id", id);

        return await comando.ExecuteNonQueryAsync() > 0;
    }
}
