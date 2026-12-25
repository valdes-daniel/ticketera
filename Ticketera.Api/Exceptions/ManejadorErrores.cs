using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Ticketera.Api.Exceptions;

public class ManejadorErrores : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {

        var (status, titulo) = exception switch
        {
            ReglaNegocioException => (400, "Regla de negocio no cumplida"),
            NoEncontradoException => (404, "Recurso no encontrado"),
            _ => (0, "")
        };

        if (status == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = exception.Message
        }, cancellationToken);

        return true;

    }
}