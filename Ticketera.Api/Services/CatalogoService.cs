using Microsoft.EntityFrameworkCore;
using Ticketera.Api.Data;
using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public class CatalogoService(TicketeraDbContext db) : ICatalogoService
{
    public async Task<CatalogosDto> ObtenerAsync()
    {
        var areas = await db.Areas
            .AsNoTracking()
            .OrderBy(a => a.Nombre)
            .Select(a => new ItemCatalogoDto(a.Id, a.Nombre))
            .ToListAsync();

        var prioridades = await db.Prioridades
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Select(p => new PrioridadDto(p.Id, p.Nombre, p.SlaPrimeraRespuestaMin, p.SlaResolucionMin))
            .ToListAsync();

        var estados = await db.Estados
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Select(e => new ItemCatalogoDto(e.Id, e.Nombre))
            .ToListAsync();

        return new CatalogosDto(areas, prioridades, estados);
    }
}
