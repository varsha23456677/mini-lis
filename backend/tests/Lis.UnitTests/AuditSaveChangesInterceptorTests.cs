using Lis.Application.Interfaces;
using Lis.Domain.Common;
using Lis.Infrastructure.Persistence;
using Lis.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace Lis.UnitTests;

public class AuditSaveChangesInterceptorTests
{
    [Fact]
    public async Task SaveChanges_StampsCreatedFieldsAndLeavesThemOnUpdate()
    {
        var currentUser = new TestCurrentUser { UserId = 7 };
        var time = new MutableTimeProvider { UtcNow = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero) };
        await using var context = CreateContext(currentUser, time);

        var note = new Note { Text = "Collected" };
        context.Notes.Add(note);
        await context.SaveChangesAsync();

        Assert.Equal(time.UtcNow, note.CreatedAtUtc);
        Assert.Equal(7, note.CreatedByUserId);
        Assert.Null(note.UpdatedAtUtc);
        Assert.Null(note.UpdatedByUserId);

        currentUser.UserId = 8;
        time.UtcNow = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero);
        note.Text = "Received";
        await context.SaveChangesAsync();

        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), note.CreatedAtUtc);
        Assert.Equal(7, note.CreatedByUserId);
        Assert.Equal(time.UtcNow, note.UpdatedAtUtc);
        Assert.Equal(8, note.UpdatedByUserId);
    }

    [Fact]
    public async Task SaveChanges_PreservesExplicitCreatedValues()
    {
        var createdAt = new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);
        await using var context = CreateContext(new TestCurrentUser { UserId = 4 }, new MutableTimeProvider());

        var note = new Note { Text = "Seed", CreatedAtUtc = createdAt, CreatedByUserId = 1 };
        context.Notes.Add(note);
        await context.SaveChangesAsync();

        Assert.Equal(createdAt, note.CreatedAtUtc);
        Assert.Equal(1, note.CreatedByUserId);
    }

    [Fact]
    public async Task SaveChanges_LeavesCreatedByNullWhenNoUserIsSignedIn()
    {
        await using var context = CreateContext(new TestCurrentUser(), new MutableTimeProvider());

        var note = new Note { Text = "System" };
        context.Notes.Add(note);
        await context.SaveChangesAsync();

        Assert.Null(note.CreatedByUserId);
        Assert.NotEqual(default, note.CreatedAtUtc);
    }

    [Fact]
    public async Task SaveChanges_SoftDeletesInsteadOfRemovingTheRow()
    {
        var time = new MutableTimeProvider { UtcNow = new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero) };
        await using var context = CreateContext(new TestCurrentUser { UserId = 9 }, time);

        var draft = new Draft { Title = "Duplicate" };
        context.Drafts.Add(draft);
        await context.SaveChangesAsync();

        time.UtcNow = new DateTimeOffset(2026, 4, 2, 0, 0, 0, TimeSpan.Zero);
        context.Drafts.Remove(draft);
        await context.SaveChangesAsync();

        Assert.Empty(await context.Drafts.ToListAsync());

        var stored = await context.Drafts.IgnoreQueryFilters().SingleAsync();
        Assert.True(stored.IsDeleted);
        Assert.Equal(time.UtcNow, stored.UpdatedAtUtc);
        Assert.Equal(9, stored.UpdatedByUserId);
        Assert.Equal(new DateTimeOffset(2026, 4, 1, 0, 0, 0, TimeSpan.Zero), stored.CreatedAtUtc);
    }

    private static FoundationDbContext CreateContext(ICurrentUser currentUser, TimeProvider time)
    {
        var interceptor = new AuditSaveChangesInterceptor(currentUser, time);
        var options = new DbContextOptionsBuilder<FoundationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(interceptor)
            .Options;
        return new FoundationDbContext(options);
    }

    private sealed class FoundationDbContext(DbContextOptions<FoundationDbContext> options) : DbContext(options)
    {
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Draft> Drafts => Set<Draft>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            LisModelConventions.ApplySoftDeleteQueryFilters(modelBuilder);
        }
    }

    private sealed class Note : IAuditable
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTimeOffset CreatedAtUtc { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public int? UpdatedByUserId { get; set; }
    }

    private sealed class Draft : IAuditable, ISoftDeletable
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTimeOffset CreatedAtUtc { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public int? UpdatedByUserId { get; set; }
    }

    private sealed class TestCurrentUser : ICurrentUser
    {
        public int? UserId { get; set; }
    }

    private sealed class MutableTimeProvider : TimeProvider
    {
        public DateTimeOffset UtcNow { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => UtcNow;
    }
}
