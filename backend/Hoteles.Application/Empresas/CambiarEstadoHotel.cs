using Hoteles.Application.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hoteles.Application.Empresas;

public sealed partial class CambiarEstadoHotel(IAppDbContext db, IUsuarioActual usuario, ILogger<CambiarEstadoHotel> logger) : ICasoDeUso
{
    public async Task<bool> Ejecutar(int id, bool activo, CancellationToken ct)
    {
        var hotel = await db.Hoteles.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hotel is null)
            return false;

        if (activo)
            hotel.Restablecer();
        else
            hotel.Desactivar();
        await db.SaveChangesAsync(ct);
        LogEstado(logger, id, activo, usuario.Id);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Hotel {IdHotel} con activo = {Activo} por el usuario {IdUsuario}")]
    private static partial void LogEstado(ILogger logger, int idHotel, bool activo, int idUsuario);
}
