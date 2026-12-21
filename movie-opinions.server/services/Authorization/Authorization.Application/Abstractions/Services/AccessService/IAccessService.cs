using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    public interface IAccessService<TMarker>
    {
        AccessCheckResult<Guid> CheckUserAccess(User user, DateTimeOffset now);
    }
}
