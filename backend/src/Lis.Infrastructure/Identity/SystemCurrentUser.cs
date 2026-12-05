using Lis.Application.Interfaces;

namespace Lis.Infrastructure.Identity;

public sealed class SystemCurrentUser : ICurrentUser
{
    public int? UserId => null;
}
