using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.DomainEvents.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Aggregate
{
    /// <summary>
    /// Перевіряє скидання пароля на рівні агрегату, включно із сесіями та чергами.
    ///
    /// (Checks aggregate password reset flows, including refresh sessions and tracking queues.)
    /// </summary>
    public partial class UserTests
    {
        #region Request
        [Fact]
        public void RequestPasswordReset_NoCurrentRequest_CreatesRequestEventAndSingleUserUpdate()
        {
            var user = User();
            var now = Time.AddMinutes(1);

            var result = user.RequestPasswordReset(now);

            Assert.True(result.IsSuccess);
            Assert.Same(result.Value, Child<UserPasswordReset>(user, "_resetPassword"));
            Assert.Equal(user.Id, result.Value.UserId);
            Assert.Equal(now.AddMinutes(30), result.Value.ExpiresAt);
            Assert.True(user.IsResetPasswword);
            Assert.Same(result.Value, Assert.Single(user.AggregateChanges.OfType<UserPasswordResetCreated>()).UserPasswordReset);
            Assert.Equal(2, user.AggregateChanges.Count);
            Assert.Equal(now, user.UpdatedAt);
            Assert.Equal(now, Assert.Single(user.AggregateChanges.OfType<UserUpdated>()).OccurredOn);

            var fact = Assert.IsType<UserResetPasswordRequestEvent>(Assert.Single(user.DomainEvents));

            Assert.Equal(result.Value.Id, fact.UserPasswordResetId);
            Assert.Equal(user.Id, fact.UserId);
            Assert.Same(user.Login, fact.Login);
            Assert.Equal(now, fact.OccurredOn);

            Reload(user);
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(1L)]
        public void RequestPasswordReset_ExistingDeadline_ReplacesOnlyElapsedRequest(long delta)
        {
            var user = User();
            var first = user.RequestPasswordReset(Time).Value;
            user = Reload(user);
            var before = new UserSnapshot(user);
            var now = first.ExpiresAt.AddTicks(delta);

            var result = user.RequestPasswordReset(now);

            if (delta < 0)
            {
                Assert.True(result.IsFailure);
                before.AssertUnchanged(user);
                return;
            }

            Assert.True(result.IsSuccess);
            Assert.NotEqual(first.Id, result.Value.Id);
            Assert.Equal(ResetStatus.Expired, first.Status);
            Assert.Equal(now, first.ExpiredAt);
            Assert.Equal(ResetStatus.Active, result.Value.Status);
            Assert.Same(result.Value, Child<UserPasswordReset>(user, "_resetPassword"));
            Assert.Same(first, Assert.Single(user.AggregateChanges.OfType<UserPasswordResetUpdated>()).UserPasswordReset);
            Assert.Single(user.AggregateChanges.OfType<UserPasswordResetCreated>());
            Assert.Single(user.AggregateChanges.OfType<UserUpdated>());
            Assert.Equal(3, user.AggregateChanges.Count);

            var fact = Assert.IsType<UserResetPasswordRequestEvent>(Assert.Single(user.DomainEvents));

            Assert.Equal(result.Value.Id, fact.UserPasswordResetId);

            Assert.Equal(now, user.UpdatedAt);

            Reload(user);
        }
        #endregion

        #region Confirm and cancel
        public static IEnumerable<object[]> ConfirmationCases()
        {
            foreach (var confirm in new[] { true, false })
            {
                foreach (var point in new[] { -1, 0, 1, 2, 3 })
                {
                    foreach (var correctId in new[] { true, false })
                    {
                        foreach (var correctToken in new[] { true, false })
                        {
                            yield return new object[] { confirm, point, correctId, correctToken };
                        }
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(ConfirmationCases))]
        public void ConfirmOrCancel_TimeIdAndToken_RecordsOnlySuccessfulTransition(
            bool confirm,
            int point,
            bool correctId,
            bool correctToken)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = Reload(user);

            var now = point switch
            {
                -1 => Time.AddTicks(-1),
                0 => Time,
                1 => reset.ExpiresAt.AddTicks(-1),
                2 => reset.ExpiresAt,
                _ => reset.ExpiresAt.AddTicks(1)
            };

            var token = correctToken ? reset.PasswordResetFlowToken : PasswordResetFlowToken.Create();
            var id = correctId ? reset.Id : UserPasswordResetId.Create();
            var before = new UserSnapshot(user);
            var replacement = Password(NewPlain);

            Result Act() => confirm
                ? user.ConfirmResetPassword(token, id, Plain(), replacement, Verify, now)
                : user.CancelledResetPassword(token, id, now);

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
                before.AssertUnchanged(user);
                return;
            }

            var result = Act();
            var expected = correctId && correctToken && point < 2;

            Assert.Equal(expected, result.IsSuccess);

            if (!expected)
            {
                Assert.NotEmpty(result.Errors);
                before.AssertUnchanged(user);
                return;
            }

            Assert.False(user.IsResetPasswword);
            Assert.Null(Child<UserPasswordReset>(user, "_resetPassword"));
            Assert.Equal(confirm ? ResetStatus.Confirmed : ResetStatus.Cancelled, reset.Status);
            Assert.Equal(confirm ? now : (DateTimeOffset?)null, reset.ConfirmationTime);
            Assert.Equal(confirm ? (DateTimeOffset?)null : now, reset.CancelledTime);
            Assert.Null(reset.ExpiredAt);
            Assert.Same(reset, Assert.Single(user.AggregateChanges.OfType<UserPasswordResetUpdated>()).UserPasswordReset);
            Assert.Single(user.AggregateChanges.OfType<UserUpdated>());
            Assert.Equal(2, user.AggregateChanges.Count);
            Assert.Equal(now, user.UpdatedAt);

            if (confirm)
            {
                Assert.Same(replacement, user.Password);
                var fact = Assert.IsType<UserResetPasswordConfirmedEvent>(Assert.Single(user.DomainEvents));
                Assert.Equal(user.Id, fact.UserId);
                Assert.Equal(reset.Id, fact.UserPasswordResetId);
                Assert.Equal(now, fact.OccurredOn);
            }
            else
            {
                Assert.Empty(user.DomainEvents);
                Assert.Equal("hash:" + OldPlain, user.Password.Hash.Value);
            }

            user = Reload(user);

            var after = new UserSnapshot(user);
            Assert.True((confirm
                ? user.ConfirmResetPassword(token, id, Plain(), replacement, Verify, now)
                : user.CancelledResetPassword(token, id, now)).IsFailure
            );

            after.AssertUnchanged(user);
        }

        [Fact]
        public void CancelledResetPassword_MixedTokens_PreservesEveryRefreshToken()
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = WithTokens(user, Time.AddMinutes(1), Time.AddDays(7));
            var tokens = user.RefreshTokens.ToArray();

            var result = user.CancelledResetPassword(reset.PasswordResetFlowToken, reset.Id, Time.AddMinutes(2));

            Assert.True(result.IsSuccess);
            Assert.Equal(2, user.RefreshTokens.Count);
            Assert.All(tokens, token => Assert.Equal(TokenStatus.Active, token.TokenStatus));
            Assert.Empty(user.AggregateChanges.OfType<UserRefreshTokenUpdated>());
        }

        [Fact]
        public void ConfirmResetPassword_Success_ExpiresElapsedTokenRevokesUsableTokenAndRecordsOneRootUpdate()
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = WithTokens(user, Time.AddMinutes(1), Time.AddDays(7));
            var tokens = user.RefreshTokens.ToArray();
            var now = Time.AddMinutes(2);

            var result = user.ConfirmResetPassword(reset.PasswordResetFlowToken, reset.Id,
                Plain(), Password(NewPlain), Verify, now);

            Assert.True(result.IsSuccess);
            Assert.Empty(user.RefreshTokens);
            Assert.Equal(TokenStatus.Expired, tokens[0].TokenStatus);
            Assert.Equal(TokenStatus.Revoked, tokens[1].TokenStatus);
            Assert.Null(tokens[0].ConsumedAt);
            Assert.Null(tokens[0].RevokedAt);
            Assert.Equal(now, tokens[1].RevokedAt);
            Assert.Equal(2, user.AggregateChanges.OfType<UserRefreshTokenUpdated>().Count());
            Assert.Single(user.AggregateChanges.OfType<UserPasswordResetUpdated>());
            Assert.Single(user.AggregateChanges.OfType<UserUpdated>());
            Assert.Equal(4, user.AggregateChanges.Count);
            Assert.Single(user.DomainEvents);
            Assert.Equal(now, user.UpdatedAt);
            Reload(user);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ConfirmResetPassword_UnchangedPasswordOrMismatchedHash_DoesNotMutate(bool mismatched)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = WithTokens(user, Time.AddMinutes(1), Time.AddDays(7));
            var before = new UserSnapshot(user);
            var now = Time.AddMinutes(2);

            if (mismatched)
            {
                Assert.Throws<DomainInvalidOperationException>(
                    () => user.ConfirmResetPassword(
                        reset.PasswordResetFlowToken,
                        reset.Id,
                        Plain(),
                        Password(OldPlain),
                        Verify,
                        now
                    )
                );
            }
            else
            {
                Assert.True(
                    user.ConfirmResetPassword(
                        reset.PasswordResetFlowToken,
                        reset.Id,
                        Plain(OldPlain),
                        Password(OldPlain),
                        Verify,
                        now
                    ).IsFailure
                );
            }
            before.AssertUnchanged(user);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void ConfirmResetPassword_VerifierThrows_DoesNotChangeRequestPasswordOrTokens(int failAt)
        {
            var user = User();
            var reset = user.RequestPasswordReset(Time).Value;
            user = WithTokens(user, Time.AddMinutes(1), Time.AddDays(7));
            var before = new UserSnapshot(user);
            var cause = new InvalidOperationException("Verifier failed");
            var calls = 0;

            bool Verifier(PlainPassword plain, PasswordHash hash)
            {
                if (++calls == failAt)
                {
                    throw cause;
                }

                return Verify(plain, hash);
            }

            var actual = Assert.Throws<InvalidOperationException>(
                () => user.ConfirmResetPassword(
                    reset.PasswordResetFlowToken,
                    reset.Id,
                    Plain(),
                    Password(NewPlain),
                    Verifier,
                    Time.AddMinutes(2)
                )
            );

            Assert.Same(cause, actual);

            before.AssertUnchanged(user);
        }
        #endregion
    }
}
