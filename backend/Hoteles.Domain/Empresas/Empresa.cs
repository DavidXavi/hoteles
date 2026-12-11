using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Empresa : EntidadAuditable, IPerteneceACuenta, IActivable
{
    public int Id { get; private set; }
    public int IdCuenta { get; private set; }
    public string Ruc { get; private set; } = "";
    public string RazonSocial { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Empresa() { }

    public Empresa(int idCuenta, string ruc, string razonSocial)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idCuenta);
        IdCuenta = idCuenta;
        Ruc = Texto.Codigo(ruc);
        if (!RucValido(Ruc))
            throw new ReglaException("El RUC no es válido.", nameof(ruc));
        RazonSocial = Texto.Obligatorio(razonSocial);
    }

    public void Editar(string razonSocial) => RazonSocial = Texto.Obligatorio(razonSocial);

    public void Desactivar() => Activo = false;

    public void Restablecer() => Activo = true;

    public static bool RucValido(string? ruc)
    {
        if (ruc is null || ruc.Length != 11 || !ruc.All(char.IsAsciiDigit))
            return false;
        if (ruc[..2] is not ("10" or "15" or "17" or "20"))
            return false;
        int[] pesos = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];
        var suma = 0;
        for (var i = 0; i < 10; i++)
            suma += (ruc[i] - '0') * pesos[i];
        return ruc[10] - '0' == (11 - suma % 11) % 10;
    }
}
