using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Services;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace ClinicaVeterinaria.Controllers;

[ApiController]
[Route("api/autenticacao")]
public class AutenticacaoController : ControllerBase
{
    private readonly ConexaoBanco _banco;
    private readonly ServicoCriptografia _criptografia;

    public AutenticacaoController(ConexaoBanco banco, ServicoCriptografia criptografia)
    {
        _banco = banco;
        _criptografia = criptografia;
    }

    // Valida e-mail/senha e cria a sessão. Falha de autenticação devolve 401.
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] ModeloLogin login)
    {
        if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.Senha))
        {
            return BadRequest(new { mensagem = "Informe o e-mail e a senha." });
        }

        const string sql = @"SELECT id_usuario, nm_usuario FROM tb_usuarios
                             WHERE ds_email = @email AND ds_senha = @senha";

        await using var conexao = await _banco.AbrirConexaoAsync();
        await using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@email", login.Email.Trim());
        comando.Parameters.AddWithValue("@senha", _criptografia.Criptografar(login.Senha));

        await using var leitor = await comando.ExecuteReaderAsync();

        if (!await leitor.ReadAsync())
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }

        var nome = (string)leitor["nm_usuario"];
        HttpContext.Session.SetInt32("idUsuario", (int)leitor["id_usuario"]);
        HttpContext.Session.SetString("nomeUsuario", nome);

        return Ok(new { nome });
    }

    // Verifica a sessão ativa e devolve o nome do usuário logado (401 se vazia ou expirada).
    [HttpGet("sessao")]
    public IActionResult Sessao()
    {
        var nome = HttpContext.Session.GetString("nomeUsuario");

        if (string.IsNullOrEmpty(nome))
        {
            return Unauthorized(new { mensagem = "Sessão expirada. Faça login novamente." });
        }

        return Ok(new { nome });
    }

    // Sai do sistema limpando a sessão.
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new { mensagem = "Sessão encerrada." });
    }
}
