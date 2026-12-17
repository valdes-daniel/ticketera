using Ticketera.Api.Dtos;

namespace Ticketera.Api.Services;

public interface ICatalogoService
{
    Task<CatalogosDto> ObtenerAsync();
}
