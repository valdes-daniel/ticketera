using System.ComponentModel.DataAnnotations;

namespace Ticketera.Api.Dtos;

public class CambiarEstadoDto
{
    [Range(1, 5)]
    public int EstadoId { get; set; }
}