using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Hoteles.Domain.Comun;

public static class Texto
{
    // Una sola línea: nombres, razón social, dirección
    public static string Linea(string? valor)
    {
        if (valor is null)
            return "";
        var sb = new StringBuilder(valor.Length);
        var hayEspacio = false;
        foreach (var c in valor.Normalize(NormalizationForm.FormC))
        {
            if (char.IsWhiteSpace(c) || char.IsControl(c))
            {
                hayEspacio = true;
                continue;
            }
            if (char.GetUnicodeCategory(c) == UnicodeCategory.Format)
                continue;
            if (hayEspacio && sb.Length > 0)
                sb.Append(' ');
            hayEspacio = false;
            sb.Append(c);
        }
        return sb.ToString();
    }

    // Códigos sin espacios: RUC, DNI, serie, correo
    public static string Codigo(string? valor) => Linea(valor).Replace(" ", "", StringComparison.Ordinal);

    // Una línea que no puede quedar vacía después de limpiarla
    public static string Obligatorio(string? valor, [CallerArgumentExpression(nameof(valor))] string? campo = null)
    {
        var limpio = Linea(valor);
        return limpio.Length > 0 ? limpio : throw new ReglaException("Es obligatorio.", campo);
    }
}
