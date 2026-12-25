using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public interface ITicketService
{
    Task<int> CrearAsync(CrearTicketDto dto);
    Task<TicketsPaginaDto> ListarAsync(FiltroTicketsDto filtro);
    Task<TicketDetalleDto?> ObtenerAsync(int id);
    Task TomarAsync(int id);

    Task CambiarEstadoAsync(int id, int estadoId);


}
