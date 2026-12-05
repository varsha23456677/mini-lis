using Lis.Application.DTOs;
using Lis.Application.Interfaces;
using Lis.Domain.Entities;
using Lis.Domain.Interfaces;
namespace Lis.Application.Services;

public class TestDefinitionService : ITestDefinitionService
{
    private readonly ITestDefinitionRepository _repository;

    // Constructor injection: the framework supplies the repository
    public TestDefinitionService(ITestDefinitionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<TestDefinitionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tests = await _repository.GetAllActiveAsync(cancellationToken);
        return tests.Select(ToDto).ToList();
    }

    public async Task<TestDefinitionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var test = await _repository.GetByIdAsync(id, cancellationToken);
        return test is null ? null : ToDto(test);
    }

    private static TestDefinitionDto ToDto(TestDefinition t) =>
        new(t.Id, t.Code, t.Name, t.SampleType, t.Unit, t.ReferenceLow, t.ReferenceHigh);
}