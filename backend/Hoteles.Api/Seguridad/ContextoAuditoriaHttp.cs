using System.Diagnostics;
using System.Globalization;
using Hoteles.Application.Comun;

namespace Hoteles.Api.Seguridad;

public sealed class ContextoAuditoriaHttp(IHttpContextAccessor accesor) : IContextoAuditoria
{
    private static readonly DatosAuditoria Sistema = new(1, null, "sistema", null);

    public DatosAuditoria Actual()
    {
        var http = accesor.HttpContext;
        if (http is null)
            return Sistema;

        var sub = http.User.FindFirst("sub")?.Value;
        return new DatosAuditoria(
            sub is null ? 0 : int.Parse(sub, CultureInfo.InvariantCulture),
            http.Connection.RemoteIpAddress?.ToString(),
            http.Request.Headers.UserAgent.ToString(),
            Activity.Current?.TraceId.ToString());
    }
}
