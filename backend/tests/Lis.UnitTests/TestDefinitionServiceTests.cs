using Lis.Domain.Interfaces;
using Lis.Application.Services;
using Lis.Domain.Entities;

namespace Lis.UnitTests;

public class TestDefinitionServiceTests
{
    // A fake repository that keeps data in memory
    private sealed class FakeRepository : ITestDefinitionRepository
    {
        private readonly List<TestDefinition> _items;

        public FakeRepository(params TestDefinition[] items) => _items = items.ToList();

        public Task<IReadOnlyList<TestDefinition>> GetAllActiveAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<TestDefinition>>(_items.Where(t => t.IsActive).ToList());

        public Task<TestDefinition?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.FirstOrDefault(t => t.Id == id));
    }

    private static TestDefinition Hemoglobin() => new()
    {
        Id = 1, Code = "HGB", Name = "Hemoglobin", SampleType = "Blood",
        Unit = "g/dL", ReferenceLow = 12m, ReferenceHigh = 17.5m
    };

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        var service = new TestDefinitionService(new FakeRepository(Hemoglobin()));

        var result = await service.GetAllAsync();

        var dto = Assert.Single(result);
        Assert.Equal("HGB", dto.Code);
        Assert.Equal(12m, dto.ReferenceLow);
    }

    [Fact]
    public async Task GetAllAsync_ExcludesInactiveTests()
    {
        var inactive = Hemoglobin();
        inactive.IsActive = false;
        var service = new TestDefinitionService(new FakeRepository(inactive));

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenTestDoesNotExist()
    {
        var service = new TestDefinitionService(new FakeRepository(Hemoglobin()));

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }
}