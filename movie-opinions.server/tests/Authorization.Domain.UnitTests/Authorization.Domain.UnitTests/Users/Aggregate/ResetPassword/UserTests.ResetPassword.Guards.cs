using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.Action;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersPendingAction.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Enums;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate.ResetPassword
{
    public partial class UserResetGuardsTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void ConfirmResetPassword_NullRequiredArgument_ThrowsWithoutChanges(int argument)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = Reload(user);
            var before = new UserSnapshot(user);

            Assert.Throws<DomainDataInconsistencyException>(
                () => user.ConfirmResetPassword(
                    argument == 0 ? null! : reset.PasswordResetFlowToken,
                    argument == 1 ? null! : reset.Id,
                    argument == 2 ? null! : Plain(),
                    argument == 3 ? null! : Password(NewPlain),
                    argument == 4 ? null! : Verify,
                    Time.AddMinutes(1)
                )
            );

            before.AssertUnchanged(user);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void CancelledResetPassword_NullTokenOrId_ThrowsWithoutChanges(bool nullToken)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = Reload(user);
            var before = new UserSnapshot(user);

            Assert.Throws<DomainDataInconsistencyException>(
                () => user.CancelledResetPassword(
                    nullToken ? null! : reset.PasswordResetFlowToken,
                    nullToken ? reset.Id : null!,
                    Time
                )
            );

            before.AssertUnchanged(user);
        }

        [Theory]
        [InlineData(0, false)]
        [InlineData(0, true)]
        [InlineData(1, false)]
        [InlineData(1, true)]
        [InlineData(2, false)]
        [InlineData(2, true)]
        public void ResetOperations_DeletedOrBannedUser_RejectsBeforeChangingCurrentRequest(int operation, bool deleted)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;

            if (deleted)
            {
                Assert.True(user.Delete(Time.AddMinutes(1), DeletionReason.Create(null).Value).IsSuccess);
            }
            else
            {
                Assert.True(
                    user.AddRestrictions(
                        new[]
                        {
                            new RestrictionData
                            {
                                RestrictionType = RestrictionType.Ban,
                                RestrictionRule = RestrictionRule.Create("Test ban", 10).Value,
                                ImposedBy = "Test"
                            }
                        },
                        Time.AddMinutes(1)
                    ).IsSuccess
                );
            }

            user = Reload(user);
            var before = new UserSnapshot(user);
            var now = Time.AddMinutes(2);

            var result = operation switch
            {
                0 => user.RequestPasswordReset(now),
                1 => user.CancelledResetPassword(reset.PasswordResetFlowToken, reset.Id, now),
                _ => user.ConfirmResetPassword(reset.PasswordResetFlowToken, reset.Id,
                    Plain(), Password(NewPlain), Verify, now)
            };

            Assert.True(result.IsFailure);
            Assert.Equal(ResetStatus.Active, reset.Status);
            before.AssertUnchanged(user);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void ConfirmResetPassword_SeparatePendingAction_RetainsAgreedIndependentFlow(int kind)
        {
            var user = User();
            var scheduled = kind switch
            {
                0 => user.RequestLoginChange(Login("new@example.com"), Time),
                1 => user.RequestPasswordChange(Plain(), Password(NewPlain), Verify, Time),
                _ => user.RequestAccountDeletion("Test", Time)
            };
            Assert.True(scheduled.IsSuccess);
            var action = scheduled.Value;
            user = Reload(user);
            var reset = user.RequestPasswordReset(Time.AddMinutes(1)).Value;
            user = Reload(user);

            var result = user.ConfirmResetPassword(reset.PasswordResetFlowToken, reset.Id,
                Plain(), Password(NewPlain), Verify, Time.AddMinutes(2));

            Assert.True(result.IsSuccess);
            Assert.True(user.IsAction);
            Assert.Same(action, Child<UserPendingAction>(user, "_action"));
            Assert.Equal(ActionStatus.Active, action.Status);
            Assert.Empty(user.AggregateChanges.OfType<UserPendingActionUpdated>());
        }
    }
}
