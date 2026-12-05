using Lis.Domain.Entities;

namespace Lis.Domain.Interfaces;

public interface ITestDefinitionRepository
{
    Task<IReadOnlyList<TestDefinition>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<TestDefinition?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}