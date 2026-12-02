using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClinicaVeterinaria.Services;

// Protege controladores/rotas: sem sessão ativa (ou expirada) devolve 401.
public class ExigeSessaoAttribute : Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext contexto)
    {
        var nomeUsuario = contexto.HttpContext.Session.GetString("nomeUsuario");

        if (string.IsNullOrEmpty(nomeUsuario))
        {
            contexto.Result = new UnauthorizedObjectResult(
                new { mensagem = "Sessão expirada. Faça login novamente." });
        }
    }

    public void OnActionExecuted(ActionExecutedContext contexto)
    {
    }
}
