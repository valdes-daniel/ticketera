namespace Ticketera.Api.Data.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;   // Solicitante, Agente, Admin
    public int? AreaId { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }

    public Area? Area { get; set; }
}
