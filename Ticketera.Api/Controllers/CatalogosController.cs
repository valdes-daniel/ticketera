using Microsoft.AspNetCore.Mvc;
using Ticketera.Api.Dtos;
using Ticketera.Api.Services;

namespace Ticketera.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogosController(ICatalogoService catalogoService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CatalogosDto>> Get()
    {
        var catalogos = await catalogoService.ObtenerAsync();
        return Ok(catalogos);
    }
}
