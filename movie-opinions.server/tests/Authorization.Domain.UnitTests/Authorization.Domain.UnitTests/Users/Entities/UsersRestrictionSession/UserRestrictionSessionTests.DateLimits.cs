using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersRestrictionSession
{
    public class UserRestrictionSessionDateLimitsTests
    {
        private static UserRestriction Restriction(UserId owner, int duration, DateTimeOffset time)
            => UserRestriction.Create(
                owner,
                RestrictionType.ChatMute,
                RestrictionRule.Create("Test", duration).Value,
                "Test",
                null,
                time
            );

        [Theory]
        [InlineData(-1L, false)]
        [InlineData(0L, false)]
        [InlineData(1L, false)]
        [InlineData(-1L, true)]
        [InlineData(0L, true)]
        [InlineData(1L, true)]
        public void CreateOrRestore_LatestEndDate_EnforcesDateTimeOffsetRange(long delta, bool restore)
        {
            var owner = UserId.Create();
            var time = DateTimeOffset.MaxValue.AddMinutes(-10).AddTicks(delta);
            var restriction = Restriction(owner, 10, time);
            UserRestrictionSession Act() => restore
                ? UserRestrictionSession.Restore(
                    UserRestrictionSessionId.Create(),
                    owner,
                    new[] { restriction.Id },
                    RestrictionType.ChatMute,
                    10,
                    time
                )
                : UserRestrictionSession.Create(owner, new[] { restriction }, time);

            if (delta > 0)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else
            {
                Assert.Equal(DateTimeOffset.MaxValue.AddTicks(delta), Act().GetExpirationDate());
            }
        }

        [Theory]
        [InlineData(9, false)]
        [InlineData(10, false)]
        [InlineData(11, false)]
        [InlineData(9, true)]
        [InlineData(10, true)]
        [InlineData(11, true)]
        public void AddRestrictions_NewEndDate_ValidatesBeforeMutatingSession(int extraMinutes, bool validateOnly)
        {
            var owner = UserId.Create();
            var time = DateTimeOffset.MaxValue.AddMinutes(-20);
            var first = Restriction(owner, 10, time);
            var session = UserRestrictionSession.Create(owner, new[] { first }, time);
            var next = Restriction(owner, extraMinutes, time.AddMinutes(5));
            var ids = session.ActiveRestrictionIds.ToArray();
            void Act()
            {
                if (validateOnly)
                {
                    session.ValidateCanAddRestrictions(new[] { next }, next.CreatedAt);
                }
                else
                {
                    session.AddRestrictions(new[] { next }, next.CreatedAt);
                }
            }

            if (extraMinutes > 10)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else
            {
                Act();
            }

            if (extraMinutes > 10 || validateOnly)
            {
                Assert.Equal(10, session.TotalBlockedMinutes);
                Assert.Equal(ids, session.ActiveRestrictionIds);
            }
            else
            {
                Assert.Equal(10 + extraMinutes, session.TotalBlockedMinutes);
                Assert.Contains(next.Id, session.ActiveRestrictionIds);
                Assert.Equal(time.AddMinutes(10 + extraMinutes), session.GetExpirationDate());
            }
        }
    }
}
