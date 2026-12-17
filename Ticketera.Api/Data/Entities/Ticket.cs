namespace Ticketera.Api.Data.Entities;

public class Ticket
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;   // Incidente, Requerimiento

    public int AreaId { get; set; }
    public int PrioridadId { get; set; }
    public int EstadoId { get; set; }
    public int SolicitanteId { get; set; }
    public int? AgenteId { get; set; }

    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaPrimeraRespuesta { get; set; }
    public DateTime? FechaResolucion { get; set; }
    public DateTime? FechaCierre { get; set; }

    public Area Area { get; set; } = null!;
    public Prioridad Prioridad { get; set; } = null!;
    public Estado Estado { get; set; } = null!;
    public Usuario Solicitante { get; set; } = null!;
    public Usuario? Agente { get; set; }

    public List<Comentario> Comentarios { get; set; } = new();
    public List<HistorialTicket> Historial { get; set; } = new();
}
