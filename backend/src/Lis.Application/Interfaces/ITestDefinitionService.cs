using Lis.Application.DTOs;

namespace Lis.Application.Interfaces;

public interface ITestDefinitionService
{
    Task<IReadOnlyList<TestDefinitionDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TestDefinitionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}