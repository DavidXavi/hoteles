using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Hotel : EntidadAuditable, IPerteneceACuenta, IActivable
{
    public int Id { get; private set; }
    public int IdCuenta { get; private set; }
    public int IdEmpresa { get; private set; }
    public string Nombre { get; private set; } = "";
    public string Direccion { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Hotel() { }

    public Hotel(Empresa empresa, string nombre, string direccion)
    {
        ArgumentNullException.ThrowIfNull(empresa);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(empresa.Id);
        IdCuenta = empresa.IdCuenta;
        IdEmpresa = empresa.Id;
        Nombre = Texto.Obligatorio(nombre);
        Direccion = Texto.Obligatorio(direccion);
    }
    public void Editar(string nombre, string direccion)
    {
        Nombre = Texto.Obligatorio(nombre);
        Direccion = Texto.Obligatorio(direccion);
    }

    public void Desactivar() => Activo = false;

    public void Restablecer() => Activo = true;
}
