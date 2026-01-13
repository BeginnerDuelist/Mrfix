using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MrFix.Shared.Models.Dto.ValidationDto;

namespace MrFix.Shared.Exceptions.Handlers;

public sealed class ValidationExceptionHandler(
    ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        logger.LogWarning("Validation failed: {Errors}", 
            string.Join(", ", validationException.Errors.Select(e => $"{e.PropertyName}: {e.ErrorCode}")));

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        httpContext.Response.ContentType = "application/problem+json";

        List<ValidationErrorDto> errors = validationException.Errors
            .Select(e => new ValidationErrorDto(e.PropertyName, errorCode: e.ErrorCode))
            .ToList();

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest,
            Instance = httpContext.Request.Path,
            Extensions =
            {
                 ["traceId"] = httpContext.TraceIdentifier,
                 ["errors"] = errors
            }
        }, cancellationToken);

        return true;
    }
}

