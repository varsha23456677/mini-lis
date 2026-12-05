using Lis.Domain.Interfaces;
using Lis.Domain.Entities;
using Lis.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lis.Infrastructure.Repositories;

public class TestDefinitionRepository : ITestDefinitionRepository
{
    private readonly LisDbContext _context;

    public TestDefinitionRepository(LisDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TestDefinition>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TestDefinitions
            .AsNoTracking()
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<TestDefinition?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TestDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }
}