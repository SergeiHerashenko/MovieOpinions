using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    public class UserPasswordResetRestorationTests
    {
        [Theory]
        [InlineData("valid")]
        [InlineData("foreign-owner")]
        [InlineData("created-before-user")]
        [InlineData("missing-updated")]
        [InlineData("updated-before-reset")]
        [InlineData("confirmed")]
        [InlineData("cancelled")]
        [InlineData("expired")]
        public void Restore_CurrentReset_EnforcesOwnershipTimeAndActiveStatus(string scenario)
        {
            var user = User();
            var owner = scenario == "foreign-owner" ? UserId.Create() : user.Id;
            var createdAt = scenario == "created-before-user" ? Time.AddTicks(-1) : Time.AddMinutes(2);

            var status = scenario switch
            {
                "confirmed" => ResetStatus.Confirmed,

                "cancelled" => ResetStatus.Cancelled,

                "expired" => ResetStatus.Expired,

                _ => ResetStatus.Active
            };
            var reset = UserPasswordReset.Restore(
                UserPasswordResetId.Create(),
                owner,
                PasswordResetFlowToken.Create(),
                createdAt.AddMinutes(30),
                status == ResetStatus.Confirmed ? createdAt : null,
                status == ResetStatus.Expired ? createdAt.AddMinutes(30) : null,
                status == ResetStatus.Cancelled ? createdAt : null,
                status,
                createdAt
            );

            DateTimeOffset? updatedAt = scenario switch
            {
                "missing-updated" => null,

                "updated-before-reset" => Time.AddMinutes(1),

                _ => Time.AddMinutes(3)
            };

            User Act() => Domain.Users.Aggregate.User.Restore(
                user.Id,
                user.CreatedAt,
                user.Login,
                user.Password,
                user.Role,
                updatedAt,
                null,
                0,
                user.Restrictions,
                user.RestrictionSessions,
                user.RefreshTokens,
                null,
                null,
                reset
            );

            if (scenario is "created-before-user" or "updated-before-reset")
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else if (scenario != "valid")
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else
            {
                var restored = Act();
                Assert.True(restored.IsResetPasswword);
                Assert.Same(reset, Child<UserPasswordReset>(restored, "_resetPassword"));
                Assert.Empty(restored.AggregateChanges);
                Assert.Empty(restored.DomainEvents);
            }
        }
    }
}
