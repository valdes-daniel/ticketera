namespace Ticketera.Api.Data.Entities;

public class Comentario
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int UsuarioId { get; set; }
    public string Texto { get; set; } = string.Empty;
    public bool EsInterno { get; set; }
    public DateTime Fecha { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public Usuario Usuario { get; set; } = null!;
}
