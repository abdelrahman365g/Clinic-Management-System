using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClinicManagement.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = exception is AppException app
            ? new ProblemDetails{Title = ReasonPhrases.GetReasonPhrase(app.StatusCode), Status = app.StatusCode, Detail = app.Message, Instance = httpContext.Request.Path}
            : new ProblemDetails{Title = "Internal Server Error", Status = StatusCodes.Status500InternalServerError, Detail = "An unexpected error occurred.", Instance = httpContext.Request.Path};

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}