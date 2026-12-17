namespace Ticketera.Api.Data.Entities;

public class Prioridad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int SlaPrimeraRespuestaMin { get; set; }
    public int SlaResolucionMin { get; set; }
}
