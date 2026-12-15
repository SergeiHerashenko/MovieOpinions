using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.Contracts;
using Authorization.Domain.Users.DomainEvents;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules;
using Authorization.Domain.Users.Enums;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    /// <summary>
    /// Перевіряє записи кореня окремо від дочірніх змін та вкладених флоу.
    ///
    /// (Checks root records separately from child changes and nested flows.)
    /// </summary>
    public class UserChangeTrackingTests
    {
        [Theory]
        [InlineData("CreateToken")]
        [InlineData("ConsumeToken")]
        [InlineData("ConsumeExpiredToken")]
        [InlineData("RevokeToken")]
        [InlineData("ExpireToken")]
        [InlineData("TerminateTokens")]
        [InlineData("AddBan")]
        [InlineData("Delete")]
        [InlineData("ConfirmPasswordChange")]
        [InlineData("ConfirmAccountDeletion")]
        [InlineData("ThirdFailedAttempt")]
        [InlineData("LoginSuccess")]
        public void Mutation_IncludingNestedCommands_RecordsExactlyOneCurrentUserUpdate(string operation)
        {
            var user = WithTokens(User(), Time.AddMinutes(1), Time.AddDays(7));

            UserPendingAction? action = null;

            if (operation == "ThirdFailedAttempt")
            {
                Assert.True(user.RecordFailedPasswordAttempt(Time).IsSuccess);
                Assert.True(user.RecordFailedPasswordAttempt(Time).IsSuccess);
            }

            if (operation == "ConfirmPasswordChange")
            {
                action = user.RequestPasswordChange(Plain(), Password(NewPlain), Verify, Time).Value;
            }

            if (operation == "ConfirmAccountDeletion")
            {
                action = user.RequestAccountDeletion("Test", Time).Value;
            }

            user = Reload(user);
            var now = Time.AddMinutes(2);
            var token = operation is "ExpireToken" or "ConsumeExpiredToken"
                ? user.RefreshTokens.First() : user.RefreshTokens.Last();

            switch (operation)
            {
                case "CreateToken":
                    Assert.True(user.CreateRefreshToken(Device(), Ip(), now).IsSuccess);
                    break;

                case "ConsumeToken":
                    Assert.True(user.ConsumeRefreshToken(token.Id, now).IsSuccess);
                    break;

                case "ConsumeExpiredToken":
                    Assert.True(user.ConsumeRefreshToken(token.Id, now).IsFailure);
                    break;

                case "RevokeToken":
                    Assert.True(user.RevokeRefreshToken(token.Id, now).IsSuccess);
                    break;

                case "ExpireToken":
                    Assert.True(user.ExpireRefreshToken(token.Id, now).IsSuccess);
                    break;

                case "TerminateTokens":
                    user.TerminateAllRefreshToken(now);
                    break;

                case "AddBan":
                    Assert.True(
                        user.AddRestrictions(
                            new[]
                            {
                                new RestrictionData
                                {
                                    RestrictionType = RestrictionType.Ban,
                                    RestrictionRule = RestrictionRule.Create("Ban", 10).Value,
                                    ImposedBy = "Test"
                                }
                            },
                            now
                        ).IsSuccess
                    );
                    break;

                case "Delete":
                    Assert.True(user.Delete(now, DeletionReason.Create(null).Value).IsSuccess);
                    break;

                case "ConfirmPasswordChange":
                    Assert.True(user.ConfirmPasswordChange(action!.ConfirmationToken, action.Id, now).IsSuccess);
                    break;

                case "ConfirmAccountDeletion":
                    Assert.True(user.ConfirmAccountDeletion(action!.ConfirmationToken, action.Id, now).IsSuccess);
                    break;

                case "ThirdFailedAttempt":
                    Assert.True(user.RecordFailedPasswordAttempt(now).IsSuccess);
                    break;

                case "LoginSuccess":
                    Assert.True(user.LoginSuccess(Device(), Ip(), now).IsSuccess);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(operation));
            }

            var change = Assert.Single(user.AggregateChanges.OfType<UserUpdated>());

            Assert.Same(user, change.User);
            Assert.Equal(now, change.OccurredOn);
            Assert.Equal(now, user.UpdatedAt);
            Assert.DoesNotContain(user.AggregateChanges, item => item is UserCreated);
            Assert.All(user.AggregateChanges, item => Assert.Equal(now, item.OccurredOn));

            Reload(user);
        }

        [Fact]
        public void RegistrationSignInFlow_CoalescesRootUpdatesAndKeepsCreationAndRegistrationFact()
        {
            var user = Domain.Users.Aggregate.User.Create(Login(), Password(), Time);
            var created = Assert.IsType<UserCreated>(Assert.Single(user.AggregateChanges));
            var registered = Assert.IsType<UserRegisteredEvent>(Assert.Single(user.DomainEvents));

            Assert.True(user.LoginSuccess(Device(), Ip(), Time).IsSuccess);

            var previousUpdate = Assert.Single(user.AggregateChanges.OfType<UserUpdated>());

            Assert.True(user.CreateRefreshToken(Device(), Ip(), Time).IsSuccess);
            Assert.Same(created, Assert.Single(user.AggregateChanges.OfType<UserCreated>()));

            var currentUpdate = Assert.Single(user.AggregateChanges.OfType<UserUpdated>());

            Assert.NotSame(previousUpdate, currentUpdate);
            Assert.Same(user, currentUpdate.User);
            Assert.Same(registered, Assert.Single(user.DomainEvents));
            Assert.Equal(3, user.AggregateChanges.Count);
            Assert.Equal(Time, user.UpdatedAt);

            Reload(user);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void EmptyTokenCollection_PreparationOrTermination_DoesNotRecordAnUpdate(bool prepareOnly)
        {
            var user = User();
            var before = new UserSnapshot(user);

            if (prepareOnly) Assert.Empty(user.PrepareRefreshTokenTermination(Time.AddMinutes(1)));
            else user.TerminateAllRefreshToken(Time.AddMinutes(1));

            before.AssertUnchanged(user);
            Assert.Null(user.UpdatedAt);
        }
    }
}
