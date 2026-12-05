using System.Reflection;
using Lis.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Lis.Infrastructure.Persistence;

public static class LisModelConventions
{
    private static readonly ValueConverter<DateTimeOffset, DateTime> CreatedAtConverter = new(
        value => value.UtcDateTime,
        value => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)));

    private static readonly ValueConverter<DateTimeOffset?, DateTime?> UpdatedAtConverter = new(
        value => value.HasValue ? value.Value.UtcDateTime : null,
        value => value.HasValue
            ? new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Utc))
            : null);

    public static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType.IsAbstract || !typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                continue;

            var method = typeof(LisModelConventions)
                .GetMethod(nameof(ApplySoftDeleteQueryFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(entityType.ClrType);
            method.Invoke(null, [modelBuilder]);
        }
    }

    public static void PreserveExistingTimestampStorage(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType.IsAbstract || !typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.Property(nameof(BaseEntity.CreatedAtUtc))
                .HasConversion(CreatedAtConverter)
                .HasColumnType("datetime2");
            entity.Property(nameof(BaseEntity.UpdatedAtUtc))
                .HasConversion(UpdatedAtConverter)
                .HasColumnType("datetime2");

            // These columns are part of the domain model. The current database does not have
            // them yet, and Phase 1 does not add a migration.
            entity.Ignore(nameof(BaseEntity.CreatedByUserId));
            entity.Ignore(nameof(BaseEntity.UpdatedByUserId));
        }
    }

    private static void ApplySoftDeleteQueryFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ISoftDeletable
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(entity => !entity.IsDeleted);
    }
}
