using Hoteles.Domain.Comun;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Api.Middleware;

public sealed class ManejadorReglas(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int Estado, string Titulo)? respuesta = exception switch
        {
            ReglaException => (StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "No tienes acceso a este recurso."),
            EstadoException => (StatusCodes.Status409Conflict, exception.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Otra persona cambió este registro. Vuelve a cargarlo."),
            _ => null,
        };
        if (respuesta is not var (estado, titulo))
            return false;

        httpContext.Response.StatusCode = estado;
        var detalle = new ProblemDetails { Title = titulo, Status = estado };
        if (exception is ReglaException { Campo: string campo })
            detalle.Extensions["errors"] = new Dictionary<string, string[]> { [campo] = [titulo] };
        return await problemas.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = detalle, Exception = exception });
    }
}
