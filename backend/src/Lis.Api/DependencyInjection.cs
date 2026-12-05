using Lis.Api.ExceptionHandling;
using Lis.Api.Filters;
using Lis.Api.Infrastructure;
using Lis.Api.Middleware;
using Lis.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Lis.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.Replace(ServiceDescriptor.Scoped<ICurrentUser, HttpContextCurrentUser>());
        services.AddScoped<RequestValidationFilter>();
        services.AddControllers(options =>
        {
            options.Filters.AddService<RequestValidationFilter>();
        });
        services.AddOpenApi();
        return services;
    }

    public static WebApplication UseCorrelationId(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        return app;
    }
}
