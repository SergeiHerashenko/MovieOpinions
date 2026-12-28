using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using static Authorization.Domain.UnitTests.TestSupport.DomainTestData;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersPasswordReset
{
    /// <summary>
    /// Перевіряє узгодженість усіх дат стану та дозволені переходи скидання пароля.
    ///
    /// (Checks every lifecycle timestamp combination and allowed password reset transitions.)
    /// </summary>
    public class UserPasswordResetTests
    {
        #region Factories and matrix
        private static DateTimeOffset Deadline => Time.AddMinutes(30);
        private static DateTimeOffset? At(int point) => point switch
        {
            -2 => null,
            -1 => Time.AddTicks(-1),
            0 => Time,
            1 => Deadline.AddTicks(-1),
            2 => Deadline,
            _ => Deadline.AddTicks(1)
        };

        private static UserPasswordReset Restore(ResetStatus status)
            => UserPasswordReset.Restore(
                UserPasswordResetId.Create(),
                UserId.Create(),
                PasswordResetFlowToken.Create(),
                Deadline,
                status == ResetStatus.Confirmed ? Time : null,
                status == ResetStatus.Expired ? Deadline : null,
                status == ResetStatus.Cancelled ? Time : null, status, Time
            );

        private static object State(UserPasswordReset value)
            => (
                value.Id,
                value.UserId,
                value.PasswordResetFlowToken,
                value.CreatedAt,
                value.ExpiresAt,
                value.Status,
                value.ConfirmationTime,
                value.ExpiredAt,
                value.CancelledTime
            );

        public static IEnumerable<object[]> RestoreCases()
        {
            foreach (var status in Enum.GetValues<ResetStatus>())
            {
                foreach (var confirmation in new[] { -2, -1, 0, 1, 2, 3 })
                {
                    foreach (var expiration in new[] { -2, -1, 0, 1, 2, 3 })
                    {
                        foreach (var cancellation in new[] { -2, -1, 0, 1, 2, 3 })
                        {
                            yield return new object[] { status, confirmation, expiration, cancellation };
                        }
                    }
                }
            }
        }

        public static IEnumerable<object[]> TransitionCases()
        {
            foreach (var status in Enum.GetValues<ResetStatus>())
            {
                foreach (var operation in new[] { "Confirm", "Cancel", "Expire" })
                {
                    foreach (var point in new[] { -1, 0, 1, 2, 3 })
                    {
                        foreach (var validateOnly in new[] { true, false })
                        {
                            foreach (var correctToken in operation == "Expire" ? new[] { true } : new[] { true, false })
                            {
                                yield return new object[] { status, operation, point, validateOnly, correctToken };
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region Create and Restore
        [Fact]
        public void Create_ValidOwner_InitializesThirtyMinuteActiveRequestWithoutEvents()
        {
            var owner = UserId.Create();
            var value = UserPasswordReset.Create(owner, Time);

            Assert.Same(owner, value.UserId);
            Assert.NotEqual(Guid.Empty, value.Id.Value);
            Assert.Equal(7, value.Id.Value.Version);
            Assert.Equal(Time, value.CreatedAt);
            Assert.Equal(Deadline, value.ExpiresAt);
            Assert.Equal(ResetStatus.Active, value.Status);
            Assert.NotNull(value.PasswordResetFlowToken);
            Assert.Null(value.ConfirmationTime);
            Assert.Null(value.ExpiredAt);
            Assert.Null(value.CancelledTime);
            Assert.Empty(value.DomainEvents);
            Assert.Empty(value.AggregateChanges);
        }

        [Fact]
        public void Create_NullOwner_ThrowsDataInconsistency()
        {
            Assert.Throws<DomainDataInconsistencyException>(() => UserPasswordReset.Create(null!, Time));
        }

        [Theory]
        [MemberData(nameof(RestoreCases))]
        public void Restore_StatusAndAllLifecycleDates_RejectsEveryInconsistentCombination(
            ResetStatus status,
            int confirmation,
            int expiration,
            int cancellation)
        {
            var confirmedAt = At(confirmation);
            var expiredAt = At(expiration);
            var cancelledAt = At(cancellation);
            var valid = status switch
            {
                ResetStatus.Active => confirmation == -2 && expiration == -2 && cancellation == -2,

                ResetStatus.Confirmed => confirmation is 0 or 1 && expiration == -2 && cancellation == -2,

                ResetStatus.Expired => confirmation == -2 && expiration is 2 or 3 && cancellation == -2,

                ResetStatus.Cancelled => confirmation == -2 && expiration == -2 && cancellation is 0 or 1,

                _ => false
            };

            UserPasswordReset Act() => UserPasswordReset.Restore(
                UserPasswordResetId.Create(),
                UserId.Create(),
                PasswordResetFlowToken.Create(),
                Deadline,
                confirmedAt,
                expiredAt,
                cancelledAt,
                status,
                Time
            );

            if (!valid)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);

                return;
            }
            var value = Act();

            Assert.Equal(status, value.Status);
            Assert.Equal(confirmedAt, value.ConfirmationTime);
            Assert.Equal(expiredAt, value.ExpiredAt);
            Assert.Equal(cancelledAt, value.CancelledTime);
            Assert.Empty(value.AggregateChanges);
            Assert.Empty(value.DomainEvents);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Restore_NullRequiredObject_ThrowsDataInconsistency(int argument)
        {
            Assert.Throws<DomainDataInconsistencyException>(
                () => UserPasswordReset.Restore(
                    argument == 0 ? null! : UserPasswordResetId.Create(),
                    argument == 1 ? null! : UserId.Create(),
                    argument == 2 ? null! : PasswordResetFlowToken.Create(),
                    Deadline,
                    null,
                    null,
                    null,
                    ResetStatus.Active,
                    Time
                )
            );
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(999)]
        public void Restore_UndefinedStatus_ThrowsDataInconsistency(int status)
        {
            Assert.Throws<DomainDataInconsistencyException>(() => Restore((ResetStatus)status));
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        public void Restore_NonPositiveLifetime_ThrowsInvariantViolation(long duration)
        {
            Assert.Throws<DomainInvariantViolationException>(
                () => UserPasswordReset.Restore(
                    UserPasswordResetId.Create(),
                    UserId.Create(),
                    PasswordResetFlowToken.Create(),
                    Time.AddTicks(duration),
                    null,
                    null,
                    null,
                    ResetStatus.Active,
                    Time
                )
            );
        }
        #endregion

        #region Transitions
        [Theory]
        [MemberData(nameof(TransitionCases))]
        public void Transition_StatusTimeTokenAndValidation_EnforcesPreconditionsWithoutPartialMutation(
            ResetStatus status,
            string operation,
            int point,
            bool validateOnly,
            bool correctToken)
        {
            var value = Restore(status);
            var token = correctToken ? value.PasswordResetFlowToken : PasswordResetFlowToken.Create();
            var now = At(point)!.Value;
            var before = State(value);
            var canTransition = operation == "Expire" ? point >= 2 : point < 2 && correctToken;

            void Act()
            {
                if (operation == "Expire")
                {
                    if (validateOnly)
                    {
                        value.ValidateCanExpire(now);
                    }
                    else
                    {
                        value.MarkAsExpired(now);
                    }

                    return;
                }
                if (validateOnly)
                {
                    var result = operation == "Confirm"
                        ? value.ValidateConfirmation(token, now) : value.ValidateCancellation(token, now);
                    Assert.Equal(canTransition, result.IsSuccess);

                    if (!canTransition)
                    {
                        Assert.NotEmpty(result.Errors);
                    }
                }
                else if (operation == "Confirm")
                {
                    value.MarkAsConfirmed(token, now);
                }
                else
                {
                    value.MarkAsCancelled(token, now);
                }
            }

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(Act);
            }
            else if (status != ResetStatus.Active)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
            }
            else if (!canTransition && (!validateOnly || operation == "Expire"))
            {
                Assert.Throws<DomainInvalidOperationException>(Act);
            }
            else
            {
                Act();

                if (!validateOnly)
                {
                    Assert.Equal(
                        operation switch
                        {
                            "Confirm" => ResetStatus.Confirmed,
                            "Cancel" => ResetStatus.Cancelled,
                            _ => ResetStatus.Expired
                        },
                        value.Status
                    );
                    Assert.Equal(operation == "Confirm" ? now : (DateTimeOffset?)null, value.ConfirmationTime);
                    Assert.Equal(operation == "Cancel" ? now : (DateTimeOffset?)null, value.CancelledTime);
                    Assert.Equal(operation == "Expire" ? now : (DateTimeOffset?)null, value.ExpiredAt);

                    var restored = UserPasswordReset.Restore(
                        value.Id,
                        value.UserId,
                        value.PasswordResetFlowToken,
                        value.ExpiresAt,
                        value.ConfirmationTime,
                        value.ExpiredAt,
                        value.CancelledTime,
                        value.Status,
                        value.CreatedAt
                    );

                    Assert.Equal(State(value), State(restored));

                    return;
                }
            }
            Assert.Equal(before, State(value));
            Assert.Empty(value.DomainEvents);
            Assert.Empty(value.AggregateChanges);
        }

        [Theory]
        [InlineData(true, true)]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(false, false)]
        public void ConfirmOrCancel_NullToken_ThrowsBeforeChangingActiveRequest(bool confirm, bool validateOnly)
        {
            var value = Restore(ResetStatus.Active);
            var before = State(value);
            Assert.Throws<DomainDataInconsistencyException>(
                () =>
                    {
                        if (validateOnly)
                        {
                            if (confirm)
                            {
                                value.ValidateConfirmation(null!, Time);
                            }
                            else
                            {
                                value.ValidateCancellation(null!, Time);
                            }
                        }
                        else
                        {
                            if (confirm)
                            {
                                value.MarkAsConfirmed(null!, Time);
                            }
                            else
                            {
                                value.MarkAsCancelled(null!, Time);
                            }
                        }
                    }
                );
            Assert.Equal(before, State(value));
        }

        [Theory]
        [InlineData(ResetStatus.Active)]
        [InlineData(ResetStatus.Confirmed)]
        [InlineData(ResetStatus.Cancelled)]
        [InlineData(ResetStatus.Expired)]
        public void Queries_StatusAndTime_UseStoredStatusAndInclusiveExpiration(ResetStatus status)
        {
            var value = Restore(status);

            foreach (var point in new[] { -1, 0, 1, 2, 3 })
            {
                var now = At(point)!.Value;
                Assert.Equal(status == ResetStatus.Active && point is 0 or 1, value.IsActive(now));
                Assert.Equal(Deadline, value.GetExpirationDate());
            }

            Assert.Empty(value.AggregateChanges);
            Assert.Empty(value.DomainEvents);
        }
        #endregion
    }
}
