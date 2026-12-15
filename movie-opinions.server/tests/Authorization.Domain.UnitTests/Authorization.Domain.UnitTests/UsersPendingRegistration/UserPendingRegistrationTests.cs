using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using Authorization.Domain.UsersPendingRegistration.Enums;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UnitTests.UsersPendingRegistration
{
    /// <summary>
    /// Перевіряє повну матрицю переходів реєстрації з фіксованим UTC.
    ///
    /// (Checks the complete registration transition matrix with a fixed UTC timestamp.)
    /// </summary>
    public class UserPendingRegistrationTests
    {
        #region Factories and matrix
        private static readonly DateTimeOffset T0 = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

        private static Login Login() =>
            Domain.Common.ValueObjects.LoginUser.Login.From(Email.Restore("test@example.com"));
        private static Password Password(string value = "HASH") =>
            Domain.Common.ValueObjects.PasswordUser.Password.Restore(PasswordHash.Restore(value));

        private static UserPendingRegistration Restore(PendingRegistrationStatus status)
            => UserPendingRegistration.Restore(
                UserPendingRegistrationId.Create(),
                Login(),
                Password(),
                RegistrationFlowToken.Create(),
                T0,
                T0.AddHours(1),
                status == PendingRegistrationStatus.Completed ? T0.AddMinutes(1) : null,
                status
            );

        public static IEnumerable<object[]> TransitionCases()
        {
            foreach (var status in Enum.GetValues<PendingRegistrationStatus>())
            {
                foreach (var operation in new[] { "Start", "Return", "Complete", "Expire", "Refresh" })
                {
                    foreach (var time in new[] { -1, 0, 1, 2, 3 })
                    {
                        foreach (var correctToken in new[] { true, false })
                        {
                            yield return new object[] { status, operation, time, correctToken };
                        }
                    }
                }
            }
        }

        private static DateTimeOffset At(int point) => point switch
        {
            -1 => T0.AddTicks(-1),
            0 => T0,
            1 => T0.AddHours(1).AddTicks(-1),
            2 => T0.AddHours(1),
            _ => T0.AddHours(1).AddTicks(1)
        };

        private static Result Execute(
            UserPendingRegistration value,
            string operation,
            RegistrationFlowToken token,
            DateTimeOffset now)
            => operation switch
            {
                "Start" => value.StartProcessing(token, now),
                "Return" => value.ReturnToActive(token, now),
                "Complete" => value.Complete(token, now),
                "Expire" => value.Expire(token, now),
                "Refresh" => value.Refresh(token, Password("NEW.HASH"), now),
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };


        private static object State(UserPendingRegistration value)
            => (
                value.Id,
                value.CreatedAt,
                value.Login,
                value.Password,
                value.RegistrationFlowToken,
                value.ExpiresAt,
                value.CompletedTime,
                value.Status
            );
        #endregion

        #region Create and Restore
        [Fact]
        public void Create_ValidData_InitializesOneHourLifetimeAndRecordsCreationAndRequest()
        {
            var login = Login();
            var password = Password();
            var value = UserPendingRegistration.Create(login, password, T0);

            Assert.NotEqual(Guid.Empty, value.Id.Value);
            Assert.Equal(7, value.Id.Value.Version);
            Assert.Same(login, value.Login);
            Assert.Same(password, value.Password);
            Assert.Equal(T0, value.CreatedAt);
            Assert.Equal(T0.AddHours(1), value.ExpiresAt);
            Assert.Null(value.CompletedTime);
            Assert.Equal(PendingRegistrationStatus.Active, value.Status);

            Assert.Same(
                value,
                Assert.IsType<UserPendingRegistrationCreated>(
                    Assert.Single(value.AggregateChanges)
                ).UserPendingRegistration
            );

            var fact = Assert.IsType<UserRegistrationRequestedEvent>(Assert.Single(value.DomainEvents));
            Assert.Equal(value.Id, fact.PendingRegistrationId);
            Assert.Same(login, fact.Login);
            Assert.Equal(T0, fact.OccurredOn);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Create_NullRequiredObject_ThrowsWithoutReturningEntity(bool nullLogin)
        {
            Assert.Throws<DomainDataInconsistencyException>(
                () => UserPendingRegistration.Create(nullLogin ? null! : Login(), nullLogin ? Password() : null!, T0)
            );
        }

        public static IEnumerable<object[]> RestoreCases()
        {
            foreach (var status in Enum.GetValues<PendingRegistrationStatus>())
            {
                foreach (var point in new[] { -2, -1, 0, 1, 2, 3 })
                {
                    yield return new object[] { status, point };
                }
            }
        }

        [Theory]
        [MemberData(nameof(RestoreCases))]
        public void Restore_StatusAndConfirmationTime_EnforcesStoredState(PendingRegistrationStatus status, int point)
        {
            DateTimeOffset? confirmation = point == -2 ? null : At(point);
            var valid = status == PendingRegistrationStatus.Completed
                ? confirmation >= T0 && confirmation < T0.AddHours(1)
                : confirmation is null;

            UserPendingRegistration Act() => UserPendingRegistration.Restore(
                UserPendingRegistrationId.Create(),
                Login(),
                Password(),
                RegistrationFlowToken.Create(),
                T0,
                T0.AddHours(1),
                confirmation,
                status
            );

            if (!valid)
            {
                Assert.Throws<DomainInvariantViolationException>(Act);
                return;
            }

            var value = Act();
            Assert.Equal(status, value.Status);
            Assert.Equal(confirmation, value.CompletedTime);
            Assert.Empty(value.AggregateChanges);
            Assert.Empty(value.DomainEvents);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void Restore_NullRequiredObject_ThrowsDataInconsistency(int argument)
        {
            Assert.Throws<DomainDataInconsistencyException>(
                () => UserPendingRegistration.Restore(
                    argument == 0 ? null! : UserPendingRegistrationId.Create(),
                    argument == 1 ? null! : Login(),
                    argument == 2 ? null! : Password(),
                    argument == 3 ? null! : RegistrationFlowToken.Create(),
                    T0,
                    T0.AddHours(1),
                    null,
                    PendingRegistrationStatus.Active
                )
            );
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(999)]
        public void Restore_UndefinedStatus_ThrowsDataInconsistency(int rawStatus)
        {
            Assert.Throws<DomainDataInconsistencyException>(() => Restore((PendingRegistrationStatus)rawStatus));
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        public void Restore_NonPositiveLifetime_ThrowsInvariantViolation(long ticks)
        {
            Assert.Throws<DomainInvariantViolationException>(
                () => UserPendingRegistration.Restore(
                    UserPendingRegistrationId.Create(),
                    Login(),
                    Password(),
                    RegistrationFlowToken.Create(),
                    T0,
                    T0.AddTicks(ticks),
                    null,
                    PendingRegistrationStatus.Active
                )
            );
        }
        #endregion

        #region Transitions
        [Theory]
        [MemberData(nameof(TransitionCases))]
        public void Operation_StatusTimeAndToken_ProducesExpectedStateAndExactChanges(
            PendingRegistrationStatus status,
            string operation,
            int point,
            bool correctToken)
        {
            var value = Restore(status);
            var now = At(point);
            var token = correctToken ? value.RegistrationFlowToken : RegistrationFlowToken.Create();
            var before = State(value);

            if (point == -1)
            {
                Assert.Throws<DomainDataInconsistencyException>(() => Execute(value, operation, token, now));
                Assert.Equal(before, State(value));
                Assert.Empty(value.AggregateChanges);
                Assert.Empty(value.DomainEvents);

                return;
            }

            var expected = correctToken && operation switch
            {
                "Start" => status == PendingRegistrationStatus.Active && point < 2,

                "Return" => status == PendingRegistrationStatus.Processing,

                "Complete" => status == PendingRegistrationStatus.Processing && point < 2,

                "Expire" => status == PendingRegistrationStatus.Active && point >= 2,

                "Refresh" => status is PendingRegistrationStatus.Active or PendingRegistrationStatus.Expired,

                _ => false
            };
            var result = Execute(value, operation, token, now);

            Assert.Equal(expected, result.IsSuccess);

            if (!expected)
            {
                Assert.NotEmpty(result.Errors);
                Assert.Equal(before, State(value));
                Assert.Empty(value.AggregateChanges);
                Assert.Empty(value.DomainEvents);
                return;
            }

            if (operation == "Refresh")
            {
                var refreshed = Assert.IsType<Result<UserPendingRegistration>>(result).Value;
                Assert.Equal("NEW.HASH", refreshed.Password.Hash.Value);
                Assert.Equal(now.AddHours(1), refreshed.ExpiresAt);
                Assert.NotEqual(token, refreshed.RegistrationFlowToken);
                Assert.Equal(PendingRegistrationStatus.Active, refreshed.Status);
                Assert.Null(refreshed.CompletedTime);
                Assert.Single(refreshed.DomainEvents);

                if (status == PendingRegistrationStatus.Active && point < 2)
                {
                    Assert.Same(value, refreshed);
                    Assert.IsType<UserPendingRegistrationUpdated>(Assert.Single(refreshed.AggregateChanges));
                }
                else
                {
                    Assert.NotSame(value, refreshed);
                    Assert.NotEqual(value.Id, refreshed.Id);
                    Assert.Equal(now, refreshed.CreatedAt);
                    Assert.Equal(PendingRegistrationStatus.Expired, value.Status);
                    Assert.Empty(value.AggregateChanges);
                    Assert.Single(refreshed.AggregateChanges.OfType<UserPendingRegistrationCreated>());
                    var deleted = Assert.Single(refreshed.AggregateChanges.OfType<UserPendingRegistrationDeleted>());
                    Assert.Equal(value.Id, deleted.UserPendingRegistrationId);
                    Assert.Equal(2, refreshed.AggregateChanges.Count);
                }
                return;
            }

            var target = operation switch
            {
                "Start" => PendingRegistrationStatus.Processing,

                "Return" => PendingRegistrationStatus.Active,

                "Complete" => PendingRegistrationStatus.Completed,

                _ => PendingRegistrationStatus.Expired
            };

            Assert.Equal(target, value.Status);
            Assert.Equal(operation == "Complete" ? now : (DateTimeOffset?)null, value.CompletedTime);
            Assert.Empty(value.DomainEvents);
            var change = Assert.Single(value.AggregateChanges);
            Assert.Equal(now, change.OccurredOn);

            if (operation is "Complete" or "Expire")
            {
                Assert.IsType<UserPendingRegistrationDeleted>(change);
            }
            else
            {
                Assert.Equal(target, Assert.IsType<UserPendingRegistrationUpdated>(change).Status);
            }
        }

        [Theory]
        [InlineData("Start")]
        [InlineData("Return")]
        [InlineData("Complete")]
        [InlineData("Expire")]
        [InlineData("Refresh")]
        public void Operation_NullToken_ThrowsBeforeAnyStateChange(string operation)
        {
            var value = Restore(PendingRegistrationStatus.Active);
            var before = State(value);

            Assert.Throws<DomainDataInconsistencyException>(() => Execute(value, operation, null!, T0));
            Assert.Equal(before, State(value));
            Assert.Empty(value.AggregateChanges);
            Assert.Empty(value.DomainEvents);
        }

        [Fact]
        public void Refresh_NullPassword_ThrowsBeforeRotatingToken()
        {
            var value = Restore(PendingRegistrationStatus.Active);
            var before = State(value);

            Assert.Throws<DomainDataInconsistencyException>(
                () => value.Refresh(value.RegistrationFlowToken, null!, T0)
            );

            Assert.Equal(before, State(value));
            Assert.Empty(value.AggregateChanges);
        }

        [Theory]
        [InlineData(-1L, false)]
        [InlineData(0L, true)]
        [InlineData(1L, true)]
        public void IsExpired_ExactDeadline_UsesInclusiveBoundary(long ticks, bool expected)
        {
            var value = Restore(PendingRegistrationStatus.Active);
            Assert.Equal(expected, value.IsExpired(value.ExpiresAt.AddTicks(ticks)));
            Assert.Equal(PendingRegistrationStatus.Active, value.Status);
            Assert.Empty(value.AggregateChanges);
        }
        #endregion
    }
}
