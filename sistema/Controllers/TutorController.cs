using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Services;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace ClinicaVeterinaria.Controllers;

[ApiController]
[Route("api/tutor")]
[ExigeSessao]
public class TutorController : ControllerBase
{
    private readonly ConexaoBanco _banco;
    private readonly ServicoCriptografia _criptografia;

    public TutorController(ConexaoBanco banco, ServicoCriptografia criptografia)
    {
        _banco = banco;
        _criptografia = criptografia;
    }

    // Lista os tutores. Com o parâmetro "busca", filtra pelos que correspondem ao termo.
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? busca)
    {
        const string sql = @"SELECT id_tutor, nm_tutor, cd_cpf, ds_telefone, ds_email
                             FROM tb_tutores
                             WHERE nm_tutor LIKE @termo OR ds_email LIKE @termo OR ds_telefone LIKE @termo
                             ORDER BY nm_tutor";

        var tutores = new List<ModeloTutor>();

        await using var conexao = await _banco.AbrirConexaoAsync();
        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@termo", $"%{busca?.Trim()}%");

        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            tutores.Add(new ModeloTutor
            {
                Id = (int)leitor["id_tutor"],
                Nome = (string)leitor["nm_tutor"],
                Cpf = (string)leitor["cd_cpf"],          // já criptografado no banco
                Telefone = (string)leitor["ds_telefone"],
                Email = (string)leitor["ds_email"]
            });
        }

        return Ok(tutores);
    }

    // Edita os dados de um tutor. O CPF só é alterado se for informado (e é criptografado).
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, [FromBody] ModeloTutor tutor)
    {
        if (string.IsNullOrWhiteSpace(tutor.Nome) ||
            string.IsNullOrWhiteSpace(tutor.Telefone) ||
            string.IsNullOrWhiteSpace(tutor.Email))
        {
            return BadRequest(new { mensagem = "Preencha nome, telefone e e-mail." });
        }

        var alterarCpf = !string.IsNullOrWhiteSpace(tutor.Cpf);

        if (alterarCpf && _criptografia.SomenteDigitos(tutor.Cpf).Length != 11)
        {
            return BadRequest(new { mensagem = "O CPF deve ter 11 dígitos." });
        }

        var sql = alterarCpf
            ? @"UPDATE tb_tutores SET nm_tutor = @nome, cd_cpf = @cpf, ds_telefone = @telefone, ds_email = @email
                WHERE id_tutor = @id"
            : @"UPDATE tb_tutores SET nm_tutor = @nome, ds_telefone = @telefone, ds_email = @email
                WHERE id_tutor = @id";

        try
        {
            await using var conexao = await _banco.AbrirConexaoAsync();
            await using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@nome", tutor.Nome.Trim());
            comando.Parameters.AddWithValue("@telefone", tutor.Telefone.Trim());
            comando.Parameters.AddWithValue("@email", tutor.Email.Trim());
            comando.Parameters.AddWithValue("@id", id);
            if (alterarCpf)
            {
                comando.Parameters.AddWithValue("@cpf", _criptografia.CriptografarCpf(tutor.Cpf));
            }

            if (await comando.ExecuteNonQueryAsync() == 0)
            {
                return NotFound(new { mensagem = "Tutor não encontrado." });
            }
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            return Conflict(new { mensagem = "Já existe um tutor cadastrado com este CPF." });
        }

        return Ok(new { mensagem = "Tutor atualizado com sucesso." });
    }
}
