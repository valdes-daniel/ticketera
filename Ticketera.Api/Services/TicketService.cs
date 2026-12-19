using Ticketera.Api.Data;
using Ticketera.Api.Data.Entities;
using Ticketera.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using Ticketera.Api.Exceptions;

namespace Ticketera.Api.Services;

public class TicketService(TicketeraDbContext db) : ITicketService
{
    public async Task<int> CrearAsync(CrearTicketDto dto)
    {
        var areaExiste = await db.Areas.AnyAsync(a => a.Id == dto.AreaId);

        if(!areaExiste ){
            throw new ReglaNegocioException("El área no existe.");
        }

        var prioridadExiste = await db.Prioridades.AnyAsync(p => p.Id == dto.PrioridadId);
        if (!prioridadExiste)
        {
            throw new ReglaNegocioException("La prioridad no existe.");
        }
        
        var ticket = new Ticket
        {
            // Lo que mandó el usuario
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Tipo = dto.Tipo,
            AreaId = dto.AreaId,
            PrioridadId = dto.PrioridadId,

            // Lo que decide el servidor
            EstadoId = 1,        // Abierto
            SolicitanteId = 5,   // fijo hasta tener login
            FechaCreacion = DateTime.UtcNow
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return ticket.Id;
    }
}
