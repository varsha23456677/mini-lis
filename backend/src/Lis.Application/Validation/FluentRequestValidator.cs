using FluentValidation;
using Lis.Application.Exceptions;
using Lis.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Lis.Application.Validation;

public sealed class FluentRequestValidator(IServiceProvider services) : IRequestValidator
{
    public async Task ValidateAsync(object request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
        if (services.GetService(validatorType) is not IValidator validator)
            return;

        var result = await validator.ValidateAsync(new ValidationContext<object>(request), cancellationToken);
        if (result.IsValid)
            return;

        var errors = result.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.ErrorMessage).ToArray());

        throw new RequestValidationException(errors);
    }
}
