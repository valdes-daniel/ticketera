using System.ComponentModel.DataAnnotations;

namespace Ticketera.Api.Dtos;

public class FiltroTicketsDto{

    public int? EstadoId { get; set; }

    public int? PrioridadId { get; set; }

    public int? AreaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser 1 o mayor.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int TamanoPagina { get; set; } = 20;

}