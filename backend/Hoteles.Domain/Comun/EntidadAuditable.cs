
namespace Hoteles.Domain.Comun;

public abstract class EntidadAuditable
{
    public int UsuarioCrea { get; set; }
    public DateTime FechaCrea { get; set; }
    public int? UsuarioEdita { get; set; }
    public DateTime? FechaEdita { get; set; }
}
