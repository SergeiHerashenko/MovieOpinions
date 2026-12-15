using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestriction.Enums;
using Authorization.Domain.Users.Enums;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersRestriction
{
    public partial class UserRestrictionTests
    {
        public static IEnumerable<object[]> TransitionCases()
        {
            foreach (var type in Enum.GetValues<RestrictionType>())
            {
                foreach (var status in Enum.GetValues<RestrictionStatus>())
                {
                    foreach (var revoke in new[] { true, false })
                    {
                        foreach (var point in new[] { -1, 0, 1, 2, 3 })
                        {
                            foreach (var validateOnly in new[] { true, false })
                            {
                                yield return new object[] { type, status, revoke, point, validateOnly };
                            }
                        }
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(TransitionCases))]
        public void Transition_StatusTimeAndType_EnforcesActiveStateAndPreservesFailedState(
            RestrictionType type,
            RestrictionStatus status,
            bool revoke,
            int point,
            bool validateOnly)
        {
            var value = RestoreRestriction(status, type, revokedAt: status == RestrictionStatus.Revoked ? T0 : null);
            var now = point switch
            {
                -1 => T0.AddTicks(-1),
                0 => T0,
                1 => T0.AddMinutes(60).AddTicks(-1),
                2 => T0.AddMinutes(60),
                _ => T0.AddMinutes(60).AddTicks(1)
            };
            var before = (value.Status, value.RevokedAt);

            void Act()
            {
                if (validateOnly)
                {
                    if (revoke) value.ValidateRevocation(now);
                    else value.ValidateCanComplete(now);
                }
                else
                {
                    if (revoke) value.MarkAsRevoke(now);
                    else value.MarkAsCompleted(now);
                }
            }

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else if (status != RestrictionStatus.Active)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else
            {
                Act();

                if (!validateOnly)
                {
                    Assert.Equal(revoke ? RestrictionStatus.Revoked : RestrictionStatus.Completed, value.Status);
                    Assert.Equal(revoke ? now : (DateTimeOffset?)null, value.RevokedAt);
                    var restored = UserRestriction.Restore(
                        value.Id,
                        value.UserId,
                        value.RestrictionRule,
                        value.RestrictionType,
                        value.ImposedBy,
                        value.Reason,
                        value.Status,
                        value.CreatedAt,
                        value.RevokedAt
                    );

                    Assert.Equal(value.Status, restored.Status);
                    Assert.Equal(value.RevokedAt, restored.RevokedAt);
                    return;
                }
            }

            Assert.Equal(before, (value.Status, value.RevokedAt));
            Assert.Empty(value.DomainEvents);
            Assert.Empty(value.AggregateChanges);
        }
    }
}
