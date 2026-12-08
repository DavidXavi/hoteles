using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Cuenta : EntidadAuditable
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Cuenta() { }

    public Cuenta(string nombre)
    {
        Nombre = Texto.Obligatorio(nombre);
    }
}
