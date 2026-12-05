using Lis.Domain.Common;
using Lis.Domain.Entities;
using Lis.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lis.UnitTests;

public class LisDbContextConventionTests
{
    [Fact]
    public void ExistingTables_KeepTimestampColumnsAndDoNotRequireNewAuditColumns()
    {
        var options = new DbContextOptionsBuilder<LisDbContext>()
            .UseSqlServer("Server=localhost;Database=LisDb;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        using var context = new LisDbContext(options);
        var test = context.Model.FindEntityType(typeof(TestDefinition));
        var patient = context.Model.FindEntityType(typeof(Patient));

        Assert.NotNull(test);
        Assert.NotNull(patient);
        Assert.Equal("datetime2", test.FindProperty(nameof(BaseEntity.CreatedAtUtc))!.GetColumnType());
        Assert.Equal("datetime2", test.FindProperty(nameof(BaseEntity.UpdatedAtUtc))!.GetColumnType());
        Assert.Null(test.FindProperty(nameof(BaseEntity.CreatedByUserId)));
        Assert.Null(test.FindProperty(nameof(BaseEntity.UpdatedByUserId)));
        Assert.Null(patient.FindProperty(nameof(BaseEntity.CreatedByUserId)));
        Assert.Empty(patient.GetDeclaredQueryFilters());
    }
}
