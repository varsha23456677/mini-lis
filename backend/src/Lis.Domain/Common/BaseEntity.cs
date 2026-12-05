namespace Lis.Domain.Common;

public abstract class BaseEntity : IAuditable
{
    public int Id { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public int? CreatedByUserId { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public int? UpdatedByUserId { get; set; }
}
