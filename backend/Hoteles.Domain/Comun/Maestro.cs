namespace Hoteles.Domain.Comun;

// Lo que repiten los maestros: id, cuenta y borrado lógico
public abstract class Maestro : EntidadAuditable, IPerteneceACuenta, IActivable
{
    public int Id { get; private set; }
    public int IdCuenta { get; protected set; }
    public bool Activo { get; private set; } = true;

    public void Desactivar() => Activo = false;

    public void Restablecer() => Activo = true;
}
