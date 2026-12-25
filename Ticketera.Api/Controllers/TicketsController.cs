using Microsoft.AspNetCore.Mvc;
using Ticketera.Api.Dtos;
using Ticketera.Api.Services;

namespace Ticketera.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(ITicketService ticketService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Crear(CrearTicketDto dto)
    {
        var id = await ticketService.CrearAsync(dto);
        return StatusCode(201, new { id });
    }



    [HttpGet]
    public async Task<ActionResult<TicketsPaginaDto>> Listar([FromQuery] FiltroTicketsDto filtro)
    {
        var tickets = await ticketService.ListarAsync(filtro);
        return Ok(tickets);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDetalleDto>> Obtener(int id)
    {
        var ticket = await ticketService.ObtenerAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost("{id}/tomar")]
    public async Task<IActionResult> Tomar(int id)
    {
        await ticketService.TomarAsync(id);

        return NoContent();


    }
}
