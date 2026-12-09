namespace Hoteles.Application.Comun;

public sealed record DatosAuditoria(int IdUsuario, string? Ip, string? Navegador, string? TraceId);

public interface IContextoAuditoria
{
    DatosAuditoria Actual();
}
