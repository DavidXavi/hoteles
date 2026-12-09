using Hoteles.Application.Comun;

namespace Hoteles.Infrastructure.Jobs;

public sealed class ContextoAuditoriaSistema : IContextoAuditoria
{
    private static readonly DatosAuditoria Sistema = new(1, null, "sistema", null);
    public DatosAuditoria Actual() => Sistema;
}
