namespace Ticketera.Api.Data.Entities;

public class Estado
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool EsFinal { get; set; }
}
