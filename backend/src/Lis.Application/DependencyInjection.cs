using FluentValidation;
using Lis.Application.Interfaces;
using Lis.Application.Services;
using Lis.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Lis.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<ITestDefinitionService>();
        services.AddScoped<IRequestValidator, FluentRequestValidator>();
        services.AddScoped<ITestDefinitionService, TestDefinitionService>();
        return services;
    }
}
