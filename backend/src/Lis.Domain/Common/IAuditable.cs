namespace Lis.Domain.Common;

public interface IAuditable
{
    DateTimeOffset CreatedAtUtc { get; set; }
    int? CreatedByUserId { get; set; }
    DateTimeOffset? UpdatedAtUtc { get; set; }
    int? UpdatedByUserId { get; set; }
}
