using System.Diagnostics;

namespace Hoteles.Api.Middleware;

public sealed partial class MedirTiempoMiddleware(RequestDelegate next, ILogger<MedirTiempoMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var ruta = context.Request.Path;           // antes: se lee aquí porque los siguientes pueden cambiarla
        var reloj = Stopwatch.StartNew();

        await next(context);                       // pasa al siguiente middleware

        reloj.Stop();                              // después: la respuesta ya está armada
        LogRespuesta(logger, context.Request.Method, ruta, context.Response.StatusCode, reloj.ElapsedMilliseconds);
    }

    // El generador de código de .NET escribe el cuerpo de este método al compilar
    [LoggerMessage(Level = LogLevel.Information, Message = "{Metodo} {Ruta} respondió {Estado} en {Ms} ms")]
    private static partial void LogRespuesta(ILogger logger, string metodo, PathString ruta, int estado, long ms);
}
