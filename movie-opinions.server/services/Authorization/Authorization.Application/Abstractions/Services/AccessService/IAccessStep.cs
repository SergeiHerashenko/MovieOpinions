using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.AccessService
{
    public interface IAccessStep<TMarker>
    {
        int Priority { get; }

        AccessCheckResult<Guid> Execute(User user, DateTimeOffset now);
    }
}
