using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Ticketera.Api.Exceptions;

public class ReglaNegocioExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // 1. ¿No es mía? → que la maneje otro
        if (exception is not ReglaNegocioException)
        {
            return false;
        }

        // 2. Es mía → respondo 400 con el mensaje
        httpContext.Response.StatusCode = 400;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = 400,
            Title = "Regla de negocio no cumplida",
            Detail = exception.Message
        }, cancellationToken);

        return true;   // "listo, lo manejé"
    }
}