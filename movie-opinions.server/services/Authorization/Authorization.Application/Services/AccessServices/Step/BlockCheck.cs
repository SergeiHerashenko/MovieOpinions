using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.Errors;

namespace Authorization.Application.Services.AccessServices.Step
{
    internal sealed class BlockCheck<TMarker> : IAccessStep<TMarker>
    {
        public int Priority => 2;

        public AccessCheckResult<Guid> Execute(User user, DateTimeOffset now)
        {
            var banSession = user.RestrictionSessions
                .FirstOrDefault(x => x.RestrictionType == RestrictionType.Ban);

            if (banSession is null)
            {
                return AccessCheckResult<Guid>.Allowed();
            }

            if (now < banSession.CreatedAt)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<BlockCheck<TMarker>>(
                    nameof(now),
                    OperationType.Read,
                    "The operation time precedes the ban session creation time."
                );
            }

            if (!banSession.IsActive(now))
            {
                var revokeSessionResult = user.RevokeRestrictionSession(banSession.RestrictionType, now);

                if (revokeSessionResult.IsFailure)
                {
                    throw ApplicationDataInconsistencyException.Empty<BlockCheck<TMarker>>(
                        nameof(banSession),
                        OperationType.Delete,
                        "The previously loaded ban session could not be completed.",
                        new Dictionary<string, object>
                        {
                            ["UserId"] = user.Id.Value,
                            ["SessionId"] = banSession.Id.Value,
                            ["ErrorCodes"] = revokeSessionResult.Errors
                                .Select(error => error.Code)
                                .ToArray()
                        }
                    );
                }

                return AccessCheckResult<Guid>.Allowed();
            }

            var restrictions = user.Restrictions
                .Where(x => x.RestrictionType == banSession.RestrictionType);

            var result = BannedUserDetails.Create(user.Id, restrictions, banSession.GetRemainingTime(now));

            return AccessCheckResult<Guid>.Denied(DomainUserErrors.UserBlocked<BlockCheck<TMarker>>(), result);
        }
    }
}
