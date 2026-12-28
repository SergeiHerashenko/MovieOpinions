using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects;
using Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects.ConfirmationFlowTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Enums;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    /// <summary>
    /// Кожна команда порівнює now з останньою зміною всього агрегату.
    ///
    /// (Every command compares now against the last mutation of the complete aggregate.)
    /// </summary>
    public class UserTimestampTests
    {
        public static IEnumerable<object[]> OperationCases()
        {
            var operations = new[]
            {
                "CreateRefreshToken", "ConsumeRefreshToken", "ExpireRefreshToken", "RevokeRefreshToken",
                "TerminateAllRefreshToken", "PrepareRefreshTokenTermination", "RequestLoginChange",
                "RequestPasswordChange", "RequestAccountDeletion", "CancelledAction", "ConfirmLoginChange",
                "ConfirmPasswordChange", "ConfirmAccountDeletion", "RequestPasswordReset", "CancelledResetPassword",
                "ConfirmResetPassword", "AddRestrictions", "RemoveRestrictions", "RevokeRestrictionSession",
                "Delete", "Undelete", "TryFinalizeDeletion", "RecordFailedPasswordAttempt", "LoginSuccess"
            };

            foreach (var operation in operations)
            {
                foreach (var hasUpdatedAt in new[] { true, false })
                {
                    foreach (var delta in new[] { -1L, 0L, 1L })
                    {
                        yield return new object[] { operation, hasUpdatedAt, delta };
                    }
                }
            }
        }

        private static void Invoke(User user, string operation, DateTimeOffset now)
        {
            switch (operation)
            {
                case "CreateRefreshToken":
                    user.CreateRefreshToken(Device(), Ip(), now);
                    break;

                case "ConsumeRefreshToken":
                    user.ConsumeRefreshToken(UserRefreshTokenId.Create(), now);
                    break;

                case "ExpireRefreshToken":
                    user.ExpireRefreshToken(UserRefreshTokenId.Create(), now);
                    break;

                case "RevokeRefreshToken":
                    user.RevokeRefreshToken(UserRefreshTokenId.Create(), now);
                    break;

                case "TerminateAllRefreshToken":
                    user.TerminateAllRefreshToken(now);
                    break;

                case "PrepareRefreshTokenTermination":
                    user.PrepareRefreshTokenTermination(now);
                    break;

                case "RequestLoginChange":
                    user.RequestLoginChange(Login("new@example.com"), now);
                    break;

                case "RequestPasswordChange":
                    user.RequestPasswordChange(Plain(), Password(NewPlain), Verify, now);
                    break;

                case "RequestAccountDeletion":
                    user.RequestAccountDeletion("Test reason", now);
                    break;

                case "CancelledAction":
                    user.CancelledAction(ConfirmationFlowToken.Create(), UserPendingActionId.Create(), now);
                    break;

                case "ConfirmLoginChange":
                    user.ConfirmLoginChange(ConfirmationFlowToken.Create(), UserPendingActionId.Create(), now);
                    break;

                case "ConfirmPasswordChange":
                    user.ConfirmPasswordChange(ConfirmationFlowToken.Create(), UserPendingActionId.Create(), now);
                    break;

                case "ConfirmAccountDeletion":
                    user.ConfirmAccountDeletion(ConfirmationFlowToken.Create(), UserPendingActionId.Create(), now);
                    break;

                case "RequestPasswordReset":
                    user.RequestPasswordReset(now);
                    break;

                case "CancelledResetPassword":
                    user.CancelledResetPassword(PasswordResetFlowToken.Create(), UserPasswordResetId.Create(), now);
                    break;

                case "ConfirmResetPassword":
                    user.ConfirmResetPassword(
                        PasswordResetFlowToken.Create(),
                        UserPasswordResetId.Create(),
                        Plain(),
                        Password(NewPlain),
                        Verify,
                        now
                    );
                    break;

                case "AddRestrictions":
                    user.AddRestrictions(
                        new[]
                        {
                            new RestrictionData
                            {
                                RestrictionType = RestrictionType.ChatMute,
                                RestrictionRule = RestrictionRule.Create("Test", 10).Value,
                                ImposedBy = "Test"
                            }
                        },
                        now
                    );
                    break;

                case "RemoveRestrictions":
                    user.RemoveRestrictions(new[] { UserRestrictionId.Create() }, now);
                    break;

                case "RevokeRestrictionSession":
                    user.RevokeRestrictionSession(RestrictionType.ChatMute, now);
                    break;

                case "Delete":
                    user.Delete(now, DeletionReason.Create(null).Value);
                    break;

                case "Undelete":
                    user.Undelete(now);
                    break;

                case "TryFinalizeDeletion":
                    user.TryFinalizeDeletion(now);
                    break;

                case "RecordFailedPasswordAttempt":
                    user.RecordFailedPasswordAttempt(now);
                    break;

                case "LoginSuccess":
                    user.LoginSuccess(Device(), Ip(), now);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(operation));
            }
        }

        [Theory]
        [MemberData(nameof(OperationCases))]
        public void Command_TimeBoundary_RejectsOnlyEarlierTimestampBeforeAnyMutation(
            string operation,
            bool hasUpdatedAt,
            long delta)
        {
            var user = User();
            var anchor = Time;

            if (hasUpdatedAt)
            {
                anchor = Time.AddMinutes(5);
                Assert.True(user.RecordFailedPasswordAttempt(anchor).IsSuccess);
                user = Reload(user);
            }

            var before = new UserSnapshot(user);

            if (delta < 0)
            {
                var exception = Assert.Throws<DomainDataInconsistencyException>(
                    () => Invoke(user, operation, anchor.AddTicks(delta))
                );
                Assert.Equal("DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE", exception.ExceptionCode.Code);
                before.AssertUnchanged(user);
            }
            else
            {
                Invoke(user, operation, anchor.AddTicks(delta));
                Reload(user);
            }
        }
    }
}
