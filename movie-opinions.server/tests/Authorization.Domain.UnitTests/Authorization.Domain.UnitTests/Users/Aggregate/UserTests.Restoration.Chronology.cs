using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersPendingAction.Actions;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    public class UserChronologyRestorationTests
    {
        public static IEnumerable<object[]> BanActivityCases()
        {
            foreach (var activity in new[] { "Login", "Action", "Reset" })
            {
                foreach (var point in new[] { -1, 0, 1, 2, 3 })
                {
                    foreach (var offset in new[] { 0, 2 })
                    {
                        yield return new object[] { activity, point, offset };
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(BanActivityCases))]
        public void Restore_ActivityAgainstBan_RejectsOnlyStrictlyInsideInterval(
            string activity,
            int point,
            int offset)
        {
            var user = User();
            var start = Time.AddMinutes(5);
            var end = start.AddMinutes(10);
            var time = (point switch
            {
                -1 => start.AddTicks(-1),
                0 => start,
                1 => end.AddTicks(-1),
                2 => end,
                _ => end.AddTicks(1)
            }).ToOffset(TimeSpan.FromHours(offset));

            var restriction = UserRestriction.Create(
                user.Id,
                RestrictionType.Ban,
                RestrictionRule.Create("Test", 10).Value,
                "Test",
                null,
                start
            );

            var session = UserRestrictionSession.Create(user.Id, new[] { restriction }, start);

            var action = activity == "Action"
                ? UserPendingAction.Create(user.Id, ChangeLoginAction.Create(Login("new@example.com")), time) : null;

            var reset = activity == "Reset" ? UserPasswordReset.Create(user.Id, time) : null;

            User Act() => Domain.Users.Aggregate.User.Restore(
                user.Id,
                user.CreatedAt,
                user.Login,
                user.Password,
                user.Role,
                Time.AddMinutes(20),
                activity == "Login" ? time : null, 0,
                new[] { restriction },
                new[] { session },
                Array.Empty<UserRefreshToken>(),
                action,
                null,
                reset
            );

            if (point == 1)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else
            {
                var restored = Act();
                Assert.Single(restored.RestrictionSessions);
                Assert.Empty(restored.DomainEvents);
                Assert.Empty(restored.AggregateChanges);
            }
        }

        [Theory]
        [InlineData("Login", -1L)]
        [InlineData("Login", 0L)]
        [InlineData("Login", 1L)]
        [InlineData("Action", -1L)]
        [InlineData("Action", 0L)]
        [InlineData("Action", 1L)]
        [InlineData("Reset", -1L)]
        [InlineData("Reset", 0L)]
        [InlineData("Reset", 1L)]
        public void Restore_ActivityAgainstDeletion_RejectsActivityAfterDeletion(string activity, long delta)
        {
            var user = User();
            var deletedAt = Time.AddMinutes(5);
            var time = deletedAt.AddTicks(delta);

            var deletion = UserDeletion.Create(user.Id, user.Login, deletedAt, DeletionReason.Create(null).Value);

            var action = activity == "Action"
                ? UserPendingAction.Create(user.Id, ChangeLoginAction.Create(Login("new@example.com")), time) : null;

            var reset = activity == "Reset" ? UserPasswordReset.Create(user.Id, time) : null;

            User Act() => Domain.Users.Aggregate.User.Restore(
                user.Id,
                user.CreatedAt,
                user.Login,
                user.Password,
                user.Role,
                Time.AddMinutes(20),
                activity == "Login" ? time : null,
                0,
                user.Restrictions,
                user.RestrictionSessions,
                user.RefreshTokens,
                action,
                deletion,
                reset
            );

            if (delta > 0)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else
            {
                Assert.True(Act().IsDeleted);
            }
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(1L)]
        public void Restore_CurrentRefreshTokenAgainstBan_RequiresCreationAtOrAfterBanEnd(long delta)
        {
            var user = User();
            var start = Time.AddMinutes(5);

            var restriction = UserRestriction.Create(
                user.Id,
                RestrictionType.Ban,
                RestrictionRule.Create("Test", 10).Value,
                "Test",
                null,
                start
            );

            var session = UserRestrictionSession.Create(user.Id, new[] { restriction }, start);
            var token = UserRefreshToken.Create(user.Id, Device(), Ip(), session.GetExpirationDate().AddTicks(delta));

            User Act() => Domain.Users.Aggregate.User.Restore(
                user.Id,
                user.CreatedAt,
                user.Login,
                user.Password,
                user.Role,
                Time.AddMinutes(20),
                null,
                0,
                new[] { restriction },
                new[] { session },
                new[] { token },
                null,
                null,
                null
            );

            if (delta < 0)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else
            {
                Assert.Same(token, Assert.Single(Act().RefreshTokens));
            }
        }
    }
}
