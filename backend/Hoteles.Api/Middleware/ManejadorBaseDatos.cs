using EntityFramework.Exceptions.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Middleware;

public sealed class ManejadorBaseDatos(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var titulo = exception switch
        {
            UniqueConstraintException => "Ya existe un registro con esos datos.",
            ReferenceConstraintException => "El registro está en uso o hace referencia a uno que no existe.",
            _ => null,
        };
        if (titulo is null)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = titulo },
            Exception = exception,
        });
    }
}
