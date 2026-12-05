namespace Lis.Application.Exceptions;

public sealed record MappedException(
    int StatusCode,
    string Title,
    string? Detail,
    IReadOnlyDictionary<string, string[]>? Errors);

public static class ExceptionStatusMapper
{
    public const int BadRequest = 400;
    public const int NotFound = 404;
    public const int Conflict = 409;
    public const int Unexpected = 500;

    public static MappedException Map(Exception exception) => exception switch
    {
        RequestValidationException validation => new MappedException(
            BadRequest,
            "Validation failed.",
            null,
            validation.Errors),
        NotFoundException notFound => new MappedException(
            NotFound,
            "Resource not found.",
            notFound.Message,
            null),
        ConflictException conflict => new MappedException(
            Conflict,
            "Conflict.",
            conflict.Message,
            null),
        _ => new MappedException(
            Unexpected,
            "An unexpected error occurred.",
            "An unexpected error occurred. Quote the correlation id if you report this problem.",
            null)
    };
}
