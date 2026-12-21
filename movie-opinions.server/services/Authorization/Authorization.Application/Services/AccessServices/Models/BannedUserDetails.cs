using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class BannedUserDetails<TId> : IUserAccessDetails<TId>
    {
        public TId UserId { get; }

        public IReadOnlyCollection<RestrictionDetails> UserRestrictions { get; }

        public TimeSpan RemainingTime { get; }

        internal BannedUserDetails(
            TId userId,
            IReadOnlyCollection<RestrictionDetails> userRestrictions,
            TimeSpan remainingTime)
        {
            UserId = userId;
            UserRestrictions = userRestrictions;
            RemainingTime = remainingTime;
        }
    }

    public static class BannedUserDetails
    {
        public static BannedUserDetails<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            IEnumerable<UserRestriction> userRestrictions,
            TimeSpan remainingTime)
        {
            var restrictions = userRestrictions
                .Select(restriction => RestrictionDetails.Create(
                    restriction.RestrictionRule.Name,
                    restriction.RestrictionRule.DurationMinutes,
                    restriction.Reason)
                )
                .ToArray();

            return new(aggregateId.Value, restrictions, remainingTime);
        }
    }
}
