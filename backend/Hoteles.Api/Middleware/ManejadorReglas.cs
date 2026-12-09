using Hoteles.Domain.Comun;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Middleware;

public sealed class ManejadorReglas(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ReglaException regla)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        var detalle = new ProblemDetails { Title = regla.Message, Status = StatusCodes.Status400BadRequest };
        if (regla.Campo is not null)
            detalle.Extensions["errors"] = new Dictionary<string, string[]> { [regla.Campo] = [regla.Message] };
        return await problemas.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = detalle, Exception = exception });
    }
}
