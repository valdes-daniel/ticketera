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
    public async Task<ActionResult<List<TicketResumenDto>>> Listar([FromQuery]FiltroTicketsDto filtro)
    {
        var tickets = await ticketService.ListarAsync(filtro);
        return Ok(tickets);
    }
}
