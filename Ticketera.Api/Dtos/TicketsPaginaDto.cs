namespace Ticketera.Api.Dtos;

public record TicketsPaginaDto(
    List<TicketResumenDto> ListaTickets,
    int Total,
    int Pagina,
    int TamanoPagina
);

    