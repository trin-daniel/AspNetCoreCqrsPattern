using AspNetCoreCqrsPattern.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreCqrsPattern.WebApi.ExceptionHandlers;

public class AlreadyExistsExceptionHandler(IProblemDetailsService service) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not AlreadyExistsException alreadyExistsException)
        {
            return false;
        }

        var problemDetails = new ProblemDetails
        {
            Type = "https://datatracker.ietf.org/doc/html/rfc9110#name-409-conflict",
            Title = "Recurso duplicado",
            Status = StatusCodes.Status409Conflict,
            Detail = alreadyExistsException.Message,
            Instance = httpContext.Request.Path,
            Extensions =
            {
                ["TraceId"] = httpContext.TraceIdentifier
            }
        };
        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        await service.WriteAsync(new ProblemDetailsContext()
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });
        return true;
    }
}