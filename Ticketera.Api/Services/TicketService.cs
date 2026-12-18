using Ticketera.Api.Data;
using Ticketera.Api.Data.Entities;
using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public class TicketService(TicketeraDbContext db) : ITicketService
{
    public async Task<int> CrearAsync(CrearTicketDto dto)
    {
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
