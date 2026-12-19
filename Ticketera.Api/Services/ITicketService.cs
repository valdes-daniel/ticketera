using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public interface ITicketService {
    Task<int> CrearAsync(CrearTicketDto dto);
    Task<List<TicketResumenDto>> ListarAsync(FiltroTicketsDto filtro);
}
 