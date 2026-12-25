using Ticketera.Api.Data;
using Ticketera.Api.Data.Entities;
using Ticketera.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using Ticketera.Api.Exceptions;

namespace Ticketera.Api.Services;

public class TicketService(TicketeraDbContext db, IUsuarioActual usuarioActual) : ITicketService
{

    private static readonly Dictionary<int, int[]> Transiciones = new()
    {
        [2] = [3, 4],
        [3] = [2],
        [4] = [5, 2]

    };

    public async Task<int> CrearAsync(CrearTicketDto dto)
    {
        var areaExiste = await db.Areas.AnyAsync(a => a.Id == dto.AreaId);

        if (!areaExiste)
        {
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
            SolicitanteId = usuarioActual.Id,
            FechaCreacion = DateTime.UtcNow
        };

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return ticket.Id;
    }



    public async Task<TicketsPaginaDto> ListarAsync(FiltroTicketsDto filtro)
    {

        var consulta = db.Tickets.AsNoTracking();

        if (filtro.AreaId != null)
        {
            consulta = consulta.Where(t => t.AreaId == filtro.AreaId);
        }

        if (filtro.EstadoId != null)
        {
            consulta = consulta.Where(t => t.EstadoId == filtro.EstadoId);
        }

        if (filtro.PrioridadId != null)
        {
            consulta = consulta.Where(t => t.PrioridadId == filtro.PrioridadId);
        }

        var total = await consulta.CountAsync();


        var tickets = await consulta
            .OrderByDescending(t => t.FechaCreacion)
            .ThenByDescending(t => t.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .Select(t => new TicketResumenDto(
                t.Id,
                t.Titulo,
                t.Tipo,
                t.Area.Nombre,
                t.Prioridad.Nombre,
                t.Estado.Nombre,
                t.Agente != null ? t.Agente.Nombre : null,
                t.FechaCreacion))
            .ToListAsync();

        return new TicketsPaginaDto(tickets, total, filtro.Pagina, filtro.TamanoPagina);
    }



    public async Task<TicketDetalleDto?> ObtenerAsync(int id)
    {
        var ahora = DateTime.UtcNow;

        return await db.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TicketDetalleDto(
                t.Id,
                t.Titulo,
                t.Tipo,
                t.Area.Nombre,
                t.Prioridad.Nombre,
                t.Estado.Nombre,
                t.Agente != null ? t.Agente.Nombre : null,
                t.FechaCreacion,
                t.Descripcion,
                t.Solicitante.Nombre,
                t.FechaPrimeraRespuesta,
                t.FechaResolucion,
                t.FechaCierre,
                t.FechaCreacion.AddMinutes(t.Prioridad.SlaPrimeraRespuestaMin),
                t.FechaCreacion.AddMinutes(t.Prioridad.SlaResolucionMin),
                (t.FechaPrimeraRespuesta ?? ahora) > t.FechaCreacion.AddMinutes(t.Prioridad.SlaPrimeraRespuestaMin),
                (t.FechaResolucion ?? ahora) > t.FechaCreacion.AddMinutes(t.Prioridad.SlaResolucionMin)
                ))
            .FirstOrDefaultAsync();
    }

    public async Task TomarAsync(int id)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            throw new NoEncontradoException("El Ticket No Existe");
        }


        var rol = await db.Usuarios.Where(u => u.Id == usuarioActual.Id).Select(u => u.Rol).FirstOrDefaultAsync();

        if (rol != "Admin" && rol != "Agente")
        {
            throw new ReglaNegocioException("Solo un agente o admin pueden tomar tickets");
        }


        if (ticket.EstadoId != 1)
        {
            throw new ReglaNegocioException("Solo se pueden tomar tickets abiertos.");
        }

        ticket.AgenteId = usuarioActual.Id;
        ticket.EstadoId = 2;

        if (ticket.FechaPrimeraRespuesta == null)
        {
            ticket.FechaPrimeraRespuesta = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
    }

    public async Task CambiarEstadoAsync(int id, int estadoId)
    {
        var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            throw new NoEncontradoException("El ticket no existe");
        }

        var rol = await db.Usuarios.Where(u => u.Id == usuarioActual.Id).Select(u => u.Rol).FirstOrDefaultAsync();

        if (rol != "Admin" && rol != "Agente")
        {
            throw new ReglaNegocioException("Solo un agente o admin pueden cambiar el estado.");
        }


        if (!Transiciones.TryGetValue(ticket.EstadoId, out var permitidos) || !permitidos.Contains(estadoId))
        {
            throw new ReglaNegocioException("No se puede cambiar el ticket de En Curso a Cerrado");
        }

        var estadoAnterior = ticket.EstadoId;

        if (estadoId == 4)
        {
            ticket.FechaResolucion = DateTime.UtcNow;
        }

        if (estadoId == 5)
        {
            ticket.FechaCierre = DateTime.UtcNow;
        }

        if (estadoAnterior == 4 && estadoId == 2)
        {
            ticket.FechaResolucion = null;
        }



        ticket.EstadoId = estadoId;
        await db.SaveChangesAsync();
    }
}
