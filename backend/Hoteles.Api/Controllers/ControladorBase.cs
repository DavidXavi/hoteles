using Hoteles.Application.Comun;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Controllers;

[ApiController]
[Authorize]
public abstract class ControladorBase : ControllerBase
{
    protected IActionResult Responder<T>(Resultado<T> resultado) =>
        resultado.Exito ? Ok(resultado.Valor) : Error(resultado);

    protected IActionResult Creado<T>(Resultado<T> resultado) =>
        resultado.Exito ? Created($"{Request.Path}/{resultado.Valor}", new { id = resultado.Valor }) : Error(resultado);

    protected IActionResult SinContenido<T>(Resultado<T> resultado) =>
        resultado.Exito ? NoContent() : Error(resultado);

    protected IActionResult SinContenido(bool encontrado) => encontrado ? NoContent() : NotFound();

    protected ObjectResult Error<T>(Resultado<T> resultado) =>
        Problem(title: resultado.Error, statusCode: resultado.Estado,
            extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
}
