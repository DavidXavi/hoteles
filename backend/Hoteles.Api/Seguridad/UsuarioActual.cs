using System.Globalization;
using System.Security.Claims;
using Hoteles.Application.Comun;

namespace Hoteles.Api.Seguridad;

public sealed class UsuarioActual(IHttpContextAccessor accesor) : IUsuarioActual
{
    private ClaimsPrincipal Usuario =>
        accesor.HttpContext?.User ?? throw new InvalidOperationException("No hay una petición HTTP en curso.");

    public int Id => LeerEntero("sub");
    public int IdRol => LeerEntero("rol");
    public int IdEmpresa => LeerEntero("emp");

    private int LeerEntero(string claim) =>
        int.Parse(Usuario.FindFirstValue(claim)
            ?? throw new UnauthorizedAccessException($"El token no trae el claim {claim}."),
            CultureInfo.InvariantCulture);
}
