using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Services;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace ClinicaVeterinaria.Controllers;

[ApiController]
[Route("api/pet")]
[ExigeSessao]
public class PetController : ControllerBase
{
    private readonly ConexaoBanco _banco;

    public PetController(ConexaoBanco banco)
    {
        _banco = banco;
    }

    // Lista os pets com o nome do respectivo tutor (INNER JOIN).
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        const string sql = @"SELECT p.id_pet, p.nm_pet, p.ds_especie, p.ds_raca, p.dt_nascimento,
                                    p.id_tutor, t.nm_tutor
                             FROM tb_pets p
                             INNER JOIN tb_tutores t ON t.id_tutor = p.id_tutor
                             ORDER BY p.nm_pet";

        var pets = new List<ModeloPet>();

        await using var conexao = await _banco.AbrirConexaoAsync();
        await using var comando = new MySqlCommand(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            pets.Add(new ModeloPet
            {
                Id = (int)leitor["id_pet"],
                Nome = (string)leitor["nm_pet"],
                Especie = (string)leitor["ds_especie"],
                Raca = (string)leitor["ds_raca"],
                DataNascimento = DateOnly.FromDateTime((DateTime)leitor["dt_nascimento"]),
                IdTutor = (int)leitor["id_tutor"],
                NomeTutor = (string)leitor["nm_tutor"]
            });
        }

        return Ok(pets);
    }

    // Cadastra um novo pet associado a um tutor (chave estrangeira).
    [HttpPost]
    public async Task<IActionResult> Cadastrar([FromBody] ModeloPet pet)
    {
        if (string.IsNullOrWhiteSpace(pet.Nome) ||
            string.IsNullOrWhiteSpace(pet.Especie) ||
            string.IsNullOrWhiteSpace(pet.Raca) ||
            pet.DataNascimento == default)
        {
            return BadRequest(new { mensagem = "Preencha nome, espécie, raça e data de nascimento." });
        }

        if (pet.IdTutor <= 0)
        {
            return BadRequest(new { mensagem = "Selecione o tutor do pet." });
        }

        const string sql = @"INSERT INTO tb_pets (nm_pet, ds_especie, ds_raca, dt_nascimento, id_tutor)
                             VALUES (@nome, @especie, @raca, @nascimento, @idTutor)";

        try
        {
            await using var conexao = await _banco.AbrirConexaoAsync();
            await using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@nome", pet.Nome.Trim());
            comando.Parameters.AddWithValue("@especie", pet.Especie.Trim());
            comando.Parameters.AddWithValue("@raca", pet.Raca.Trim());
            comando.Parameters.AddWithValue("@nascimento", pet.DataNascimento.ToDateTime(TimeOnly.MinValue));
            comando.Parameters.AddWithValue("@idTutor", pet.IdTutor);

            await comando.ExecuteNonQueryAsync();
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.NoReferencedRow2)
        {
            return BadRequest(new { mensagem = "O tutor selecionado não existe." });
        }

        return Ok(new { mensagem = "Pet cadastrado com sucesso." });
    }
}
