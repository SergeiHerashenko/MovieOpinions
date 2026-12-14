using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersPendingAction.Actions;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;
using Authorization.Domain.UsersPendingRegistration;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Scenarios
{
    /// <summary>
    /// Перевіряє останній допустимий UTC та атомарність відмови при переповненні дати.
    ///
    /// (Checks the latest valid UTC instant and failure atomicity on date overflow.)
    /// </summary>
    public class ExpirationBoundaryTests
    {
        public static IEnumerable<object[]> CreationCases()
        {
            foreach (var kind in new[] { "Registration", "PendingAction", "Reset", "RefreshToken", "Deletion" })
            {
                foreach (var delta in new[] { -1L, 0L, 1L })
                {
                    yield return new object[] { kind, delta };
                }
            }
        }

        [Theory]
        [MemberData(nameof(CreationCases))]
        public void Create_LastValidTimestamp_AcceptsExactBoundaryAndRejectsNextTick(string kind, long delta)
        {
            var lifetime = kind switch
            {
                "Registration" => TimeSpan.FromHours(1),

                "PendingAction" or "Reset" => TimeSpan.FromMinutes(30),

                "RefreshToken" => TimeSpan.FromDays(7),

                _ => TimeSpan.FromDays(30)
            };

            var now = (DateTimeOffset.MaxValue - lifetime).AddTicks(delta);
            var owner = UserId.Create();

            DateTimeOffset Act() => kind switch
            {
                "Registration" => UserPendingRegistration.Create(Login(), Password(), now).ExpiresAt,

                "PendingAction" => UserPendingAction.Create(owner, ChangeLoginAction.Create(Login()), now).ExpiresAt,

                "Reset" => UserPasswordReset.Create(owner, now).ExpiresAt,

                "RefreshToken" => UserRefreshToken.Create(owner, Device(), Ip(), now).ExpiresAt,

                "Deletion" => UserDeletion.Create(owner, Login(), now, DeletionReason.Create(null).Value).RestoreUntil,

                _ => throw new ArgumentOutOfRangeException(nameof(kind))
            };

            if (delta > 0)
            {
                Assert.Throws<DomainDataInconsistencyException>(() => Act());
            }
            else
            {
                Assert.Equal(DateTimeOffset.MaxValue.AddTicks(delta), Act());
            }
        }

        [Theory]
        [InlineData("ResetReplacement")]
        [InlineData("PendingActionReplacement")]
        [InlineData("RefreshCreation")]
        [InlineData("Deletion")]
        [InlineData("MixedRestrictions")]
        [InlineData("ThirdFailedAttempt")]
        [InlineData("ConfirmDeletion")]
        public void Command_ExpirationOverflow_PreservesAllStateAndQueues(string operation)
        {
            var start = operation switch
            {
                "RefreshCreation" => DateTimeOffset.MaxValue.AddDays(-2),

                "Deletion" or "ConfirmDeletion" => DateTimeOffset.MaxValue.AddDays(-40),

                "MixedRestrictions" or "ThirdFailedAttempt" => DateTimeOffset.MaxValue.AddMinutes(-20),

                _ => DateTimeOffset.MaxValue.AddMinutes(-100)
            };

            var user = User(start);

            if (operation is "Deletion" or "ConfirmDeletion")
            {
                user = WithTokens(user, DateTimeOffset.MaxValue.AddDays(-5));
            }

            if (operation == "ThirdFailedAttempt")
            {
                Assert.True(user.RecordFailedPasswordAttempt(start).IsSuccess);
                Assert.True(user.RecordFailedPasswordAttempt(start).IsSuccess);
            }

            if (operation == "ResetReplacement")
            {
                Assert.True(user.RequestPasswordReset(start).IsSuccess);
            }

            if (operation == "PendingActionReplacement")
            {
                Assert.True(user.RequestLoginChange(Login("first@example.com"), start).IsSuccess);
            }

            UserPendingAction? pendingDeletion = null;

            if (operation == "ConfirmDeletion")
            {
                pendingDeletion = user.RequestAccountDeletion(
                    "Test",
                    DateTimeOffset.MaxValue.AddDays(-10).AddMinutes(-5)
                ).Value;
            }
            user = Reload(user);
            var before = new UserSnapshot(user);

            Assert.Throws<DomainDataInconsistencyException>(() =>
            {
                switch (operation)
                {
                    case "ResetReplacement":
                        user.RequestPasswordReset(DateTimeOffset.MaxValue.AddMinutes(-10));
                        break;

                    case "PendingActionReplacement":
                        user.RequestLoginChange(
                            Login("next@example.com"),
                            DateTimeOffset.MaxValue.AddMinutes(-10)
                        );
                        break;

                    case "RefreshCreation":
                        user.CreateRefreshToken(Device(), Ip(), start);
                        break;

                    case "Deletion":
                        user.Delete(DateTimeOffset.MaxValue.AddDays(-10), DeletionReason.Create(null).Value);
                        break;

                    case "MixedRestrictions":
                        user.AddRestrictions(new[]
                        {
                            new RestrictionData
                            {
                                RestrictionType = RestrictionType.ChatMute,
                                RestrictionRule = RestrictionRule.Create("Mute", 10).Value, ImposedBy = "Test"
                            },
                            new RestrictionData
                            {
                                RestrictionType = RestrictionType.Ban,
                                RestrictionRule = RestrictionRule.Create("Ban", 30).Value, ImposedBy = "Test"
                            }
                        }, DateTimeOffset.MaxValue.AddMinutes(-10));
                        break;

                    case "ThirdFailedAttempt":
                        user.RecordFailedPasswordAttempt(DateTimeOffset.MaxValue.AddMinutes(-5));
                        break;

                    case "ConfirmDeletion":
                        user.ConfirmAccountDeletion(
                            pendingDeletion!.ConfirmationToken,
                            pendingDeletion.Id,
                            DateTimeOffset.MaxValue.AddDays(-10)
                        );
                        break;
                }
            });

            before.AssertUnchanged(user);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void RefreshRegistration_NewExpirationOverflows_PreservesOriginalRegistration(bool expired)
        {
            var created = DateTimeOffset.MaxValue.AddMinutes(expired ? -100 : -70);
            var value = UserPendingRegistration.Create(Login(), Password(), created);

            value.ClearAggregateChanges();
            value.ClearDomainEvents();

            var before = (value.Id, value.Password, value.RegistrationFlowToken, value.Status, value.ExpiresAt);
            var now = DateTimeOffset.MaxValue.AddMinutes(expired ? -10 : -20);

            Assert.Throws<DomainDataInconsistencyException>(() =>
                value.Refresh(value.RegistrationFlowToken, Password(NewPlain), now));

            Assert.Equal(
                before,
                (value.Id, value.Password, value.RegistrationFlowToken, value.Status, value.ExpiresAt)
            );

            Assert.Empty(value.AggregateChanges);
            Assert.Empty(value.DomainEvents);
        }
    }
}
