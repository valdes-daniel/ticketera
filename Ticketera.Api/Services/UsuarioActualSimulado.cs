namespace Ticketera.Api.Services;

public class UsuarioActualSimulado(IHttpContextAccessor accessor) : IUsuarioActual
{

    public int Id
    {
        get
        {
            var valor = accessor.HttpContext?.Request.Headers["X-Usuario-Id"].FirstOrDefault();
            return int.TryParse(valor, out var id) ? id : 5;
        }
    }


}