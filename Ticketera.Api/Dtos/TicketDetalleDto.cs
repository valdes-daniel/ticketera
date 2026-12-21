namespace Ticketera.Api.Dtos;

public record TicketDetalleDto (int Id, string Titulo, string Tipo, string Area, string Prioridad, string Estado, string? Agente, DateTime FechaCreacion, string Descripcion, string Solicitante, DateTime? FechaPrimeraRespuesta,DateTime? FechaResolucion, DateTime? FechaCierre);