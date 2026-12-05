using FluentValidation;
using Lis.Application.Exceptions;
using Lis.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Lis.UnitTests;

public class RequestValidatorTests
{
    private sealed record RegisterPatient(string FirstName);

    private sealed class RegisterPatientValidator : AbstractValidator<RegisterPatient>
    {
        public RegisterPatientValidator()
        {
            RuleFor(request => request.FirstName).NotEmpty();
        }
    }

    [Fact]
    public async Task ValidateAsync_ThrowsWhenARegisteredValidatorFails()
    {
        var validator = CreateValidator(services =>
            services.AddSingleton<IValidator<RegisterPatient>, RegisterPatientValidator>());

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            validator.ValidateAsync(new RegisterPatient("")));

        Assert.Contains("FirstName", exception.Errors.Keys);
    }

    [Fact]
    public async Task ValidateAsync_AcceptsAValidRequest()
    {
        var validator = CreateValidator(services =>
            services.AddSingleton<IValidator<RegisterPatient>, RegisterPatientValidator>());

        await validator.ValidateAsync(new RegisterPatient("Amina"));
    }

    [Fact]
    public async Task ValidateAsync_SkipsObjectsThatHaveNoValidator()
    {
        var validator = CreateValidator(_ => { });

        await validator.ValidateAsync(new RegisterPatient(""));
    }

    private static FluentRequestValidator CreateValidator(Action<ServiceCollection> configure)
    {
        var services = new ServiceCollection();
        configure(services);
        return new FluentRequestValidator(services.BuildServiceProvider());
    }
}
