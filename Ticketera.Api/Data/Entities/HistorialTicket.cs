namespace Ticketera.Api.Data.Entities;

public class HistorialTicket
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UsuarioId { get; set; }
    public string Campo { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNuevo { get; set; }
    public DateTime Fecha { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}
