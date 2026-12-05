using System.Text.Json;
using Lis.Api.ExceptionHandling;
using Lis.Api.Middleware;
using Lis.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lis.UnitTests;

public class CorrelationAndExceptionTests
{
    [Fact]
    public async Task CorrelationMiddleware_KeepsAnIncomingId()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[CorrelationId.HeaderName] = "lab-req-15";
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, NullLogger<CorrelationIdMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal("lab-req-15", context.Items[CorrelationId.ItemKey]);
        Assert.Equal("lab-req-15", context.Response.Headers[CorrelationId.HeaderName]);
    }

    [Fact]
    public async Task CorrelationMiddleware_CreatesAnIdWhenTheHeaderIsMissing()
    {
        var context = new DefaultHttpContext();
        var middleware = new CorrelationIdMiddleware(_ => Task.CompletedTask, NullLogger<CorrelationIdMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        var correlationId = Assert.IsType<string>(context.Items[CorrelationId.ItemKey]);
        Assert.Equal(32, correlationId.Length);
    }

    [Fact]
    public async Task ExceptionHandler_WritesProblemDetailsWithTheCorrelationId()
    {
        var context = CreateContext();
        context.Request.Path = "/api/test-definitions/9";
        context.Items[CorrelationId.ItemKey] = "corr-9";
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            context,
            new NotFoundException("Test definition 9 was not found."),
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal("Resource not found.", document.RootElement.GetProperty("title").GetString());
        Assert.Equal("Test definition 9 was not found.", document.RootElement.GetProperty("detail").GetString());
        Assert.Equal("corr-9", document.RootElement.GetProperty("correlationId").GetString());
        Assert.Equal("/api/test-definitions/9", document.RootElement.GetProperty("instance").GetString());
    }

    [Fact]
    public async Task ExceptionHandler_HidesUnexpectedExceptionDetails()
    {
        var context = CreateContext();
        context.Items[CorrelationId.ItemKey] = "corr-500";
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        await handler.TryHandleAsync(
            context,
            new InvalidOperationException("password=secret"),
            CancellationToken.None);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.DoesNotContain("secret", body);
        Assert.Contains("corr-500", body);
    }

    private static DefaultHttpContext CreateContext()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProblemDetails();
        var context = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };
        context.Response.Body = new MemoryStream();
        return context;
    }
}
