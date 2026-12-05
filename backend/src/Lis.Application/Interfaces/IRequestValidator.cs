namespace Lis.Application.Interfaces;

public interface IRequestValidator
{
    Task ValidateAsync(object request, CancellationToken cancellationToken = default);
}
