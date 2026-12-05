using Lis.Api.Middleware;
using Lis.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Lis.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var correlationId = CorrelationId.From(httpContext);
        var mapped = ExceptionStatusMapper.Map(exception);

        if (mapped.StatusCode >= ExceptionStatusMapper.Unexpected)
        {
            logger.LogError(exception, "Unhandled exception. {CorrelationId}", correlationId);
        }
        else
        {
            logger.LogWarning(
                "Handled {ExceptionType} with status {StatusCode}. {CorrelationId}",
                exception.GetType().Name,
                mapped.StatusCode,
                correlationId);
        }

        var extensions = new Dictionary<string, object?>
        {
            ["correlationId"] = correlationId
        };
        if (mapped.Errors is not null)
            extensions["errors"] = mapped.Errors;

        await Results.Problem(
            title: mapped.Title,
            detail: mapped.Detail,
            statusCode: mapped.StatusCode,
            instance: httpContext.Request.Path,
            extensions: extensions).ExecuteAsync(httpContext);

        return true;
    }
}
