namespace Ticketera.Api.Dtos;

public record ItemCatalogoDto(int Id, string Nombre);

public record PrioridadDto(int Id, string Nombre, int SlaPrimeraRespuestaMin, int SlaResolucionMin);

public record CatalogosDto(
    List<ItemCatalogoDto> Areas,
    List<PrioridadDto> Prioridades,
    List<ItemCatalogoDto> Estados);
