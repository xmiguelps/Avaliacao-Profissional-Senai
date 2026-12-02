using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVeterinaria.Controllers;

[ApiController]
[Route("api/agendamento")]
[ExigeSessao]
public class AgendamentoController : ControllerBase
{
    private readonly RegraAgendamento _regra;

    public AgendamentoController(RegraAgendamento regra)
    {
        _regra = regra;
    }

    // Lista agendamentos (com dados do pet e do tutor) ordenados por ano de agendamento.
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return Ok(await _regra.ListarAsync());
    }

    // Atualiza a data de um agendamento já cadastrado.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarData(int id, [FromBody] ModeloAgendamento agendamento)
    {
        if (agendamento.Data == default)
        {
            return BadRequest(new { mensagem = "Informe a nova data do agendamento." });
        }

        if (!await _regra.AtualizarDataAsync(id, agendamento.Data))
        {
            return NotFound(new { mensagem = "Agendamento não encontrado." });
        }

        return Ok(new { mensagem = "Data do agendamento atualizada com sucesso." });
    }
}
