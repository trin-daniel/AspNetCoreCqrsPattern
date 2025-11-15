using AspNetCoreCqrsPattern.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreCqrsPattern.WebApi.ExceptionHandlers;

public class DomainExceptionHandler(IProblemDetailsService service) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DomainException domainException)
        {
            return false;
        }

        var problemDetails = new ProblemDetails
        {
            Type = "https://datatracker.ietf.org/doc/html/rfc9110#name-422-unprocessable-content",
            Title = "Regra de negócio violada",
            Status = StatusCodes.Status422UnprocessableEntity,
            Detail = domainException.Message,
            Instance = httpContext.Request.Path,
            Extensions =
            {
                ["TraceId"] = httpContext.TraceIdentifier
            }
        };
        httpContext.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        await service.WriteAsync(new ProblemDetailsContext()
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        });
        return true;
    }
}