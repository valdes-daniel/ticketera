namespace Ticketera.Api.Dtos; 

public record TicketResumenDto(int Id, string Titulo, string Tipo, string Area, string Prioridad, string Estado, string? Agente, DateTime FechaCreacion);