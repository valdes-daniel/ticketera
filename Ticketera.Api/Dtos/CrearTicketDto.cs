namespace Ticketera.Api.Dtos;
using System.ComponentModel.DataAnnotations;

public class CrearTicketDto(){

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;


    [Required(ErrorMessage = "La descripción es obligatorio.")]
    [StringLength(4000, ErrorMessage = "Máximo 4000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    
    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [RegularExpression("^(Incidente|Requerimiento)$", ErrorMessage = "Indica si el tipo es Incidente o Requerimiento")]
    public string Tipo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El área es obligatoria.")]
    public int AreaId { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "La Prioridad es obligatoria.")]
    public int PrioridadId { get; set; }
}