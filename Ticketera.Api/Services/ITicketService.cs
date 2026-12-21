using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public interface ITicketService {
    Task<int> CrearAsync(CrearTicketDto dto);
    Task<TicketsPaginaDto> ListarAsync(FiltroTicketsDto filtro);
}
 