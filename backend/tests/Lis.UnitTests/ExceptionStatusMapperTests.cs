using Lis.Application.Exceptions;

namespace Lis.UnitTests;

public class ExceptionStatusMapperTests
{
    [Fact]
    public void Map_ValidationException_ReturnsBadRequestAndFieldErrors()
    {
        var errors = new Dictionary<string, string[]> { ["Code"] = ["Code is required."] };

        var mapped = ExceptionStatusMapper.Map(new RequestValidationException(errors));

        Assert.Equal(ExceptionStatusMapper.BadRequest, mapped.StatusCode);
        Assert.Equal("Validation failed.", mapped.Title);
        Assert.Null(mapped.Detail);
        Assert.Equal("Code is required.", Assert.Single(mapped.Errors!["Code"]));
    }

    [Fact]
    public void Map_NotFoundException_ReturnsTheCallerMessage()
    {
        var mapped = ExceptionStatusMapper.Map(new NotFoundException("Test definition 9 was not found."));

        Assert.Equal(ExceptionStatusMapper.NotFound, mapped.StatusCode);
        Assert.Equal("Test definition 9 was not found.", mapped.Detail);
    }

    [Fact]
    public void Map_ConflictException_ReturnsConflict()
    {
        var mapped = ExceptionStatusMapper.Map(new ConflictException("This test is already on the order."));

        Assert.Equal(ExceptionStatusMapper.Conflict, mapped.StatusCode);
        Assert.Equal("This test is already on the order.", mapped.Detail);
    }

    [Fact]
    public void Map_UnexpectedException_HidesTheExceptionMessage()
    {
        var mapped = ExceptionStatusMapper.Map(new InvalidOperationException("connection string=secret"));

        Assert.Equal(ExceptionStatusMapper.Unexpected, mapped.StatusCode);
        Assert.DoesNotContain("secret", mapped.Detail);
    }
}
