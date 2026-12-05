using Lis.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Lis.Api.Filters;

public sealed class RequestValidationFilter(IRequestValidator validator) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (!ShouldValidate(argument))
                continue;

            await validator.ValidateAsync(argument!, context.HttpContext.RequestAborted);
        }

        await next();
    }

    private static bool ShouldValidate(object? argument)
    {
        if (argument is null or CancellationToken or string)
            return false;

        var type = argument.GetType();
        if (type.IsPrimitive || type.IsEnum)
            return false;

        return type.Namespace?.StartsWith("System", StringComparison.Ordinal) != true;
    }
}
