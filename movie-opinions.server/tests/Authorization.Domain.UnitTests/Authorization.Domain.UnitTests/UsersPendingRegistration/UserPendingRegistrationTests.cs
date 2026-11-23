using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using Authorization.Domain.Results;
using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.DomainEvents;
using Authorization.Domain.UsersPendingRegistration.Enums;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UnitTests.UsersPendingRegistration
{
    public class UserPendingRegistrationTests
    {
        #region Test data
        // Фіксовані дати забезпечують відтворюваність сценаріїв строку дії.
        // Fixed timestamps make lifetime scenarios reproducible.
        private static readonly DateTimeOffset T0 = new(
            2026, 11, 3,
            12, 0, 0,
            TimeSpan.Zero
        );
        #endregion

        #region Helpers
        private static Login CreateEmailLogin()
            => Login.From(Email.Restore("serhii@example.com"));

        private static Login CreatePhoneLogin()
            => Login.From(
                Phone.Restore(
                    PhoneCountryCode.Restore("+380"),
                    PhoneNationalNumber.Restore("981234567")
                )
            );

        private static Password CreatePassword(string hashValue = "TEST.HASH.1")
            => Password.Create(PasswordHash.Create(hashValue));

        private static Password CreateOtherPassword()
            => CreatePassword("TEST.HASH.2");

        private static UserPendingRegistrationId CreateFixedId()
            => UserPendingRegistrationId.Restore(
                Guid.Parse("11111111-1111-4111-8111-111111111111")
            );

        private static RegistrationFlowToken CreateFixedToken(byte fill = 0)
        {
            var bytes = new byte[64];

            Array.Fill(
                bytes,
                fill
            );

            var value = Convert.ToBase64String(bytes);

            var result = RegistrationFlowToken.Parse(value);

            Assert.True(result.IsSuccess);

            return result.Value;
        }

        private static UserPendingRegistration RestoreAggregate(
            Login? login = null,
            Password? password = null,
            DateTimeOffset? createdAt = null,
            DateTimeOffset? expiresAt = null,
            UserPendingRegistrationId? id = null,
            RegistrationFlowToken? token = null,
            PendingRegistrationStatus status = PendingRegistrationStatus.Active)
        {
            var resolvedCreatedAt = createdAt ?? T0;

            return UserPendingRegistration.Restore(
                id ?? CreateFixedId(),
                login ?? CreateEmailLogin(),
                password ?? CreatePassword(),
                token ?? CreateFixedToken(),
                resolvedCreatedAt,
                expiresAt ?? resolvedCreatedAt.AddHours(1),
                status
            );
        }

        private static void AssertEmptyValueException(
            DomainDataInconsistencyException exception,
            string field,
            string operation)
        {
            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.EMPTY_VALUE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.DataInconsistency,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                field,
                exception.Context["Field"]
            );

            Assert.Equal(
                operation,
                exception.Context["Operation"]
            );
        }

        // Очікуваний стан передається зі знімка, зробленого до операції.
        // Expected state comes from a snapshot captured before the operation.
        private static void AssertUnchangedState(
            UserPendingRegistration aggregate,
            UserPendingRegistrationId expectedId,
            Login expectedLogin,
            Password expectedPassword,
            RegistrationFlowToken expectedToken,
            string expectedTokenValue,
            DateTimeOffset expectedCreatedAt,
            DateTimeOffset expectedExpiresAt,
            PendingRegistrationStatus expectedStatus,
            object[] expectedEvents)
        {
            Assert.Same(
                expectedId,
                aggregate.Id);

            Assert.Same(
                expectedLogin,
                aggregate.Login
            );

            Assert.Same(
                expectedPassword,
                aggregate.Password
            );

            Assert.Same(
                expectedToken,
                aggregate.RegistrationFlowToken
            );

            Assert.Equal(
                expectedTokenValue,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.Equal(
                expectedCreatedAt,
                aggregate.CreatedAt
            );

            Assert.Equal(
                expectedExpiresAt,
                aggregate.ExpiresAt
            );

            Assert.Equal(
                expectedStatus,
                aggregate.Status
            );

            Assert.Equal(
                expectedEvents.Length,
                aggregate.DomainEvents.Count
            );

            for (var i = 0; i < expectedEvents.Length; i++)
            {
                Assert.Same(
                    expectedEvents[i],
                    aggregate.DomainEvents[i]
                );
            }

            Assert.Empty(aggregate.AggregateChanges);
        }

        private static void AssertUnsupportedStatusException(
            DomainDataInconsistencyException exception,
            PendingRegistrationStatus status)
        {
            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.UNSUPPORTED_TYPE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.DataInconsistency,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "status",
                exception.Context["Field"]
            );

            Assert.Equal(
                "Restore",
                exception.Context["Operation"]
            );

            Assert.Equal(
                status,
                exception.Context["Value"]
            );

            Assert.Equal(
                "An error occurred during the 'Restore' operation. Unsupported discriminator " +
                $"value '{status}' for type 'UserPendingRegistration'!",
                exception.Message
            );
        }

        private static void AssertExpiredFlowException(DomainInvalidOperationException exception)
        {
            Assert.Equal(
                "DOMAIN.INVALID_OPERATION.PRECONDITION_FAILED",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.InvalidOperation,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "Update",
                exception.Context["Operation"]
            );

            Assert.Equal(
                "Refresh",
                exception.Context["SourceContext"]
            );

            Assert.Equal(
                "The registration flow must not be expired.",
                exception.Context["Prerequisite"]
            );

            Assert.Equal(
                "Precondition failed in 'Refresh' for type 'UserPendingRegistration'. " +
                "Required prerequisite 'The registration flow must not be expired.' was not satisfied.",
                exception.Message
            );
        }
        #endregion

        #region Create
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Create_ValidArguments_SetsInitialState(bool useEmailLogin)
        {
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var password = CreatePassword();

            var aggregate = UserPendingRegistration.Create(
                login,
                password,
                T0
            );

            Assert.Same(
                login,
                aggregate.Login
            );

            Assert.Same(
                password,
                aggregate.Password
            );

            Assert.NotEqual(
                Guid.Empty,
                aggregate.Id.Value
            );

            Assert.True(RegistrationFlowToken.Parse(aggregate.RegistrationFlowToken.Value).IsSuccess);

            Assert.Equal(
                T0,
                aggregate.CreatedAt
            );

            Assert.Equal(
                T0.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Equal(
                PendingRegistrationStatus.Active,
                aggregate.Status
            );

            Assert.Empty(aggregate.AggregateChanges);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Create_ValidArguments_RecordsRegistrationRequestedEvent(bool useEmailLogin)
        {
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var password = CreatePassword();

            var aggregate = UserPendingRegistration.Create(
                login,
                password,
                T0
            );

            var domainEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                Assert.Single(aggregate.DomainEvents)
            );

            Assert.Same(
                aggregate.Id,
                domainEvent.PendingRegistrationId
            );

            Assert.Same(
                login,
                domainEvent.Login
            );

            Assert.Equal(
                T0,
                domainEvent.OccurredOn
            );
        }

        [Fact]
        public void Create_NullLogin_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Create(
                    null!,
                    CreatePassword(),
                    T0
                )
            );

            AssertEmptyValueException(
                exception,
                "login",
                "Create"
            );
        }

        [Fact]
        public void Create_NullPassword_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Create(
                    CreateEmailLogin(),
                    null!,
                    T0
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Create"
            );
        }

        [Fact]
        public void Create_BothArgumentsNull_ReportsLogin()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Create(
                    null!,
                    null!,
                    T0
                )
            );

            AssertEmptyValueException(
                exception,
                "login",
                "Create"
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(-5)]
        public void Create_ProvidedTime_PreservesTimestampAndOffset(int offsetHours)
        {
            var now = new DateTimeOffset(
                2026, 11, 3,
                12, 0, 0,
                TimeSpan.FromHours(offsetHours)
            );

            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                now
            );

            Assert.Equal(
                now,
                aggregate.CreatedAt
            );

            Assert.Equal(
                now.Offset,
                aggregate.CreatedAt.Offset
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Equal(
                now.Offset,
                aggregate.ExpiresAt.Offset
            );

            var domainEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                Assert.Single(aggregate.DomainEvents)
            );

            Assert.Equal(
                now,
                domainEvent.OccurredOn
            );

            Assert.Equal(
                now.Offset,
                domainEvent.OccurredOn.Offset
            );
        }

        [Fact]
        public void Create_SeparateCalls_GenerateDifferentIdsAndTokens()
        {
            var login = CreateEmailLogin();
            var password = CreatePassword();

            var first = UserPendingRegistration.Create(
                login,
                password,
                T0
            );

            var second = UserPendingRegistration.Create(
                login,
                password,
                T0
            );

            Assert.NotEqual(
                first.Id.Value,
                second.Id.Value
            );

            Assert.NotEqual(
                first.RegistrationFlowToken.Value,
                second.RegistrationFlowToken.Value
            );

            Assert.NotSame(
                Assert.Single(first.DomainEvents),
                Assert.Single(second.DomainEvents)
            );
        }
        #endregion

        #region Restore: stored state
        [Theory]
        [InlineData(true, PendingRegistrationStatus.Active)]
        [InlineData(true, PendingRegistrationStatus.Processing)]
        [InlineData(true, PendingRegistrationStatus.Completed)]
        [InlineData(false, PendingRegistrationStatus.Active)]
        [InlineData(false, PendingRegistrationStatus.Processing)]
        [InlineData(false, PendingRegistrationStatus.Completed)]
        public void Restore_ValidArguments_PreservesStoredState(
            bool useEmailLogin,
            PendingRegistrationStatus status)
        {
            var id = CreateFixedId();
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var password = CreatePassword();
            var token = CreateFixedToken();
            var createdAt = T0;
            var expiresAt = T0.AddHours(1);

            var aggregate = UserPendingRegistration.Restore(
                id,
                login,
                password,
                token,
                createdAt,
                expiresAt,
                status
            );

            Assert.Same(
                id,
                aggregate.Id
            );

            Assert.Same(
                login,
                aggregate.Login
            );

            Assert.Same(
                password,
                aggregate.Password
            );

            Assert.Same(
                token,
                aggregate.RegistrationFlowToken
            );

            Assert.Equal(
                createdAt,
                aggregate.CreatedAt
            );
            Assert.Equal(
                expiresAt,
                aggregate.ExpiresAt
            );
            Assert.Equal(
                status,
                aggregate.Status
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Restore_ValidArguments_HasNoEventsOrAggregateChanges(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);

            Assert.Empty(aggregate.DomainEvents);
            Assert.Empty(aggregate.AggregateChanges);
        }
        #endregion

        #region Restore: required arguments
        [Fact]
        public void Restore_NullId_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    null!,
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                "userPendingRegistrationId",
                "Restore"
            );
        }

        [Fact]
        public void Restore_NullLogin_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    null!,
                    CreatePassword(),
                    CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                "login",
                "Restore"
            );
        }

        [Fact]
        public void Restore_NullPassword_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    null!,
                    CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Restore"
            );
        }

        [Fact]
        public void Restore_NullFlowToken_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    null!,
                    T0,
                    T0.AddHours(1),
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                "registrationFlowToken",
                "Restore"
            );
        }

        [Theory]
        [InlineData(true, true, true, true, "userPendingRegistrationId")]
        [InlineData(false, true, true, true, "login")]
        [InlineData(false, false, true, true, "password")]
        public void Restore_MultipleNullArguments_ReportsFirstMissingArgument(
            bool nullId,
            bool nullLogin,
            bool nullPassword,
            bool nullToken,
            string expectedField)
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    nullId ? null! : CreateFixedId(),
                    nullLogin ? null! : CreateEmailLogin(),
                    nullPassword ? null! : CreatePassword(),
                    nullToken ? null! : CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                expectedField,
                "Restore"
            );
        }
        #endregion

        #region Restore: processing status
        [Theory]
        [InlineData(-1)]
        [InlineData(3)]
        [InlineData(int.MinValue)]
        [InlineData(int.MaxValue)]
        public void Restore_UndefinedStatus_ThrowsDomainDataInconsistencyException(int statusValue)
        {
            var status = (PendingRegistrationStatus)statusValue;

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    status
                )
            );

            AssertUnsupportedStatusException(
                exception,
                status
            );
        }

        [Fact]
        public void Restore_NullPasswordAndUndefinedStatus_ReportsPassword()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    null!,
                    CreateFixedToken(),
                    T0,
                    T0.AddHours(1),
                    (PendingRegistrationStatus)(-1)
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Restore"
            );
        }

        [Fact]
        public void Restore_UndefinedStatusAndInvalidDates_ReportsStatus()
        {
            var status = (PendingRegistrationStatus)(-1);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    T0,
                    T0,
                    status
                )
            );

            AssertUnsupportedStatusException(
                exception,
                status
            );
        }
        #endregion

        #region Restore: lifetime and validation order
        [Theory]
        [InlineData(-TimeSpan.TicksPerMinute)]
        [InlineData(-1L)]
        [InlineData(0L)]
        public void Restore_ExpirationNotAfterCreation_ThrowsDomainInvariantViolationException(long ticksOffset)
        {
            var createdAt = T0;
            var expiresAt = createdAt.AddTicks(ticksOffset);

            var exception = Assert.Throws<DomainInvariantViolationException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    createdAt,
                    expiresAt,
                    PendingRegistrationStatus.Active
                )
            );

            Assert.Equal(
                "DOMAIN.INVARIANT_VIOLATION.INVALID_STATE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.InvariantViolation,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "Restore",
                exception.Context["Operation"]
            );

            Assert.Equal(
                "Expiration time must be later than creation time.",
                exception.Context["Rule"]
            );

            Assert.Equal(
                createdAt,
                exception.Context["State_CreatedAt"]
            );
            Assert.Equal(
                expiresAt,
                exception.Context["State_ExpiresAt"]
            );
        }

        [Theory]
        [InlineData(1)]
        [InlineData(30 * TimeSpan.TicksPerMinute)]
        [InlineData(TimeSpan.TicksPerHour)]
        [InlineData(2 * TimeSpan.TicksPerHour)]
        public void Restore_PositiveLifetime_PreservesProvidedExpiration(long durationTicks)
        {
            var createdAt = T0;
            var expiresAt = createdAt.AddTicks(durationTicks);

            var aggregate = UserPendingRegistration.Restore(
                CreateFixedId(),
                CreateEmailLogin(),
                CreatePassword(),
                CreateFixedToken(),
                createdAt,
                expiresAt,
                PendingRegistrationStatus.Active
            );

            Assert.Equal(
                createdAt,
                aggregate.CreatedAt
            );
            Assert.Equal(
                expiresAt,
                aggregate.ExpiresAt
            );
        }

        // Restore зберігає історичний строк дії, навіть якщо перевірка вже показує спливання.
        // Restore preserves the stored lifetime even when an expiration check reports it elapsed.
        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Restore_ExpiredFlow_PreservesStoredState(PendingRegistrationStatus status)
        {
            var createdAt = T0;
            var expiresAt = T0.AddHours(1);

            var aggregate = UserPendingRegistration.Restore(
                CreateFixedId(),
                CreateEmailLogin(),
                CreatePassword(),
                CreateFixedToken(),
                createdAt,
                expiresAt,
                status
            );

            Assert.True(aggregate.IsExpired(expiresAt.AddTicks(1)));

            Assert.Equal(
                createdAt,
                aggregate.CreatedAt
            );

            Assert.Equal(
                expiresAt,
                aggregate.ExpiresAt
            );

            Assert.Equal(
                status,
                aggregate.Status
            );

            Assert.Empty(aggregate.DomainEvents);
        }

        // Різні UTC-зсуви можуть представляти той самий момент часу.
        // Different UTC offsets can represent the same instant.
        [Fact]
        public void Restore_EqualInstantsWithDifferentOffsets_ThrowsDomainInvariantViolationException()
        {
            var createdAt = T0;
            var expiresAt = createdAt.ToOffset(TimeSpan.FromHours(2));

            var exception = Assert.Throws<DomainInvariantViolationException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    createdAt,
                    expiresAt,
                    PendingRegistrationStatus.Active
                )
            );

            Assert.Equal(
                "Expiration time must be later than creation time.",
                exception.Context["Rule"]
            );
        }

        [Fact]
        public void Restore_LaterInstantWithEarlierLocalTime_PreservesTimestamps()
        {
            var createdAt = new DateTimeOffset(
                2026, 11, 3,
                12, 0, 0,
                TimeSpan.FromHours(2)
            );
            var expiresAt = new DateTimeOffset(
                2026, 11, 3,
                11, 30, 0,
                TimeSpan.FromHours(-5)
            );

            Assert.True(expiresAt > createdAt);

            var aggregate = UserPendingRegistration.Restore(
                CreateFixedId(),
                CreateEmailLogin(),
                CreatePassword(),
                CreateFixedToken(),
                createdAt,
                expiresAt,
                PendingRegistrationStatus.Active
            );

            Assert.Equal(
                createdAt,
                aggregate.CreatedAt
            );

            Assert.Equal(
                createdAt.Offset,
                aggregate.CreatedAt.Offset
            );

            Assert.Equal(
                expiresAt,
                aggregate.ExpiresAt
            );

            Assert.Equal(
                expiresAt.Offset,
                aggregate.ExpiresAt.Offset
            );
        }

        [Fact]
        public void Restore_EarlierInstantWithLaterLocalTime_ThrowsDomainInvariantViolationException()
        {
            var createdAt = new DateTimeOffset(
                2026, 11, 3,
                12, 0, 0,
                TimeSpan.FromHours(-5)
            );
            var expiresAt = new DateTimeOffset(
                2026, 11, 3,
                14, 0, 0,
                TimeSpan.FromHours(2)
            );

            Assert.True(expiresAt < createdAt);

            var exception = Assert.Throws<DomainInvariantViolationException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    CreatePassword(),
                    CreateFixedToken(),
                    createdAt,
                    expiresAt,
                    PendingRegistrationStatus.Active
                )
            );

            Assert.Equal(
                "Expiration time must be later than creation time.",
                exception.Context["Rule"]
            );
        }

        [Fact]
        public void Restore_NullArgumentAndInvalidDates_ReportsNullArgument()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                UserPendingRegistration.Restore(
                    CreateFixedId(),
                    CreateEmailLogin(),
                    null!,
                    CreateFixedToken(),
                    T0,
                    T0,
                    PendingRegistrationStatus.Active
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Restore"
            );
        }
        #endregion

        #region Refresh: state and event
        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Refresh_ValidArguments_RenewsFlowAndPreservesIdentity(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var originalId = aggregate.Id;
            var originalLogin = aggregate.Login;
            var originalCreatedAt = aggregate.CreatedAt;
            var originalTokenValue = aggregate.RegistrationFlowToken.Value;
            var newPassword = CreateOtherPassword();
            var now = T0.AddMinutes(10);

            aggregate.Refresh(
                newPassword,
                now
            );

            Assert.Same(
                originalId,
                aggregate.Id
            );

            Assert.Same(
                originalLogin,
                aggregate.Login
            );

            Assert.Equal(
                originalCreatedAt,
                aggregate.CreatedAt
            );

            Assert.Same(
                newPassword,
                aggregate.Password
            );

            Assert.NotEqual(
                originalTokenValue,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.True(
                RegistrationFlowToken.Parse(aggregate.RegistrationFlowToken.Value).IsSuccess
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Equal(
                PendingRegistrationStatus.Active,
                aggregate.Status
            );

            Assert.Empty(aggregate.AggregateChanges);
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Refresh_ValidArguments_RecordsRegistrationRequestedEvent(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var now = T0.AddMinutes(10);

            aggregate.Refresh(
                CreateOtherPassword(),
                now
            );

            var domainEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                Assert.Single(aggregate.DomainEvents)
            );

            Assert.Same(
                aggregate.Id,
                domainEvent.PendingRegistrationId
            );

            Assert.Same(
                aggregate.Login,
                domainEvent.Login
            );

            Assert.Equal(
                now,
                domainEvent.OccurredOn
            );
        }
        #endregion

        #region Refresh: invalid arguments
        [Fact]
        public void Refresh_NullPassword_ThrowsWithoutChangingState()
        {
            var aggregate = RestoreAggregate();
            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(5)
            );

            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Refresh(
                    null!,
                    T0.AddMinutes(10)
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Update"
            );

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active, -1L)]
        [InlineData(PendingRegistrationStatus.Active, -TimeSpan.TicksPerMinute)]
        [InlineData(PendingRegistrationStatus.Processing, -1L)]
        [InlineData(PendingRegistrationStatus.Processing, -TimeSpan.TicksPerMinute)]
        [InlineData(PendingRegistrationStatus.Completed, -1L)]
        [InlineData(PendingRegistrationStatus.Completed, -TimeSpan.TicksPerMinute)]
        public void Refresh_TimeBeforeCreation_ThrowsWithoutChangingState(
            PendingRegistrationStatus status,
            long ticksBefore)
        {
            var aggregate = RestoreAggregate(status: status);

            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();
            var earlier = T0.AddTicks(ticksBefore);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Refresh(
                    CreatePassword("TEST.HASH.3"),
                    earlier
                )
            );

            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.DataInconsistency,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "now",
                exception.Context["Field"]
            );

            Assert.Equal(
                "Update",
                exception.Context["Operation"]
            );

            Assert.Equal(
                "DateTimeOffset",
                exception.Context["ValueType"]
            );

            Assert.Equal(
                "CreatedAt",
                exception.Context["Custom_MinimumField"]
            );

            Assert.Equal(
                T0,
                exception.Context["Custom_MinimumValue"]
            );

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        [Fact]
        public void Refresh_NullPasswordAndEarlierTime_ReportsPassword()
        {
            var aggregate = RestoreAggregate();
            var expectedPassword = aggregate.Password;
            var expectedTokenValue = aggregate.RegistrationFlowToken.Value;

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Refresh(
                    null!,
                    T0.AddMinutes(-1)
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Update"
            );

            Assert.Same(
                expectedPassword,
                aggregate.Password
            );

            Assert.Equal(
                expectedTokenValue,
                aggregate.RegistrationFlowToken.Value
            );
        }
        #endregion

        #region Refresh: expiration precondition
        // На межі ExpiresAt потік уже прострочений; відмова не змінює жодного стану.
        // At ExpiresAt the flow is already expired; rejection leaves all state unchanged.
        [Theory]
        [InlineData(PendingRegistrationStatus.Active, 0L)]
        [InlineData(PendingRegistrationStatus.Active, 1L)]
        [InlineData(PendingRegistrationStatus.Active, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Processing, 0L)]
        [InlineData(PendingRegistrationStatus.Processing, 1L)]
        [InlineData(PendingRegistrationStatus.Processing, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Completed, 0L)]
        [InlineData(PendingRegistrationStatus.Completed, 1L)]
        [InlineData(PendingRegistrationStatus.Completed, TimeSpan.TicksPerDay)]
        public void Refresh_AtOrAfterExpiration_ThrowsWithoutChangingState(
            PendingRegistrationStatus status,
            long ticksAfterExpiration)
        {
            var aggregate = RestoreAggregate(status: status);
            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();
            var now = expectedExpiresAt.AddTicks(ticksAfterExpiration);

            var exception = Assert.Throws<DomainInvalidOperationException>(() =>
                aggregate.Refresh(
                    CreateOtherPassword(),
                    now
                )
            );

            AssertExpiredFlowException(exception);

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        [Fact]
        public void Refresh_ExpiredFlowWithExistingEvents_PreservesStateAndEvents()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(10)
            );

            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();

            Assert.Equal(2, expectedEvents.Length);

            var exception = Assert.Throws<DomainInvalidOperationException>(() =>
                aggregate.Refresh(
                    CreatePassword("TEST.HASH.3"),
                    expectedExpiresAt
                )
            );

            AssertExpiredFlowException(exception);

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Refresh_NullPasswordAndExpiredFlow_ReportsPasswordWithoutChangingState(
            PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Refresh(
                    null!,
                    expectedExpiresAt
                )
            );

            AssertEmptyValueException(
                exception,
                "password",
                "Update"
            );

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        // Порівнюємо моменти часу, навіть коли локальний час має інший UTC-зсув.
        // Compare instants even when the local time has a different UTC offset.
        [Theory]
        [InlineData(2)]
        [InlineData(-5)]
        public void Refresh_AtExpirationWithDifferentOffset_ThrowsPreconditionException(int offsetHours)
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var now = aggregate.ExpiresAt.ToOffset(TimeSpan.FromHours(offsetHours));

            var exception = Assert.Throws<DomainInvalidOperationException>(() =>
                aggregate.Refresh(
                    CreateOtherPassword(),
                    now
                )
            );

            AssertExpiredFlowException(exception);

            Assert.Equal(
                PendingRegistrationStatus.Processing,
                aggregate.Status
            );

            Assert.Empty(aggregate.DomainEvents);
        }
        #endregion

        #region Refresh: timestamps and renewal
        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(-5)]
        public void Refresh_AtCreationInstant_IsAllowed(int offsetHours)
        {
            var createdAt = T0;
            var aggregate = RestoreAggregate(createdAt: createdAt);
            var now = createdAt.ToOffset(TimeSpan.FromHours(offsetHours));

            aggregate.Refresh(
                CreateOtherPassword(),
                now
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Single(aggregate.DomainEvents);
        }

        [Fact]
        public void Refresh_ImmediatelyBeforeExpiration_RenewsFlow()
        {
            var aggregate = RestoreAggregate();
            var now = aggregate.ExpiresAt.AddTicks(-1);
            var newPassword = CreateOtherPassword();
            var originalTokenValue = aggregate.RegistrationFlowToken.Value;

            aggregate.Refresh(
                newPassword,
                now
            );

            Assert.Same(
                newPassword,
                aggregate.Password
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.NotEqual(
                originalTokenValue,
                aggregate.RegistrationFlowToken.Value
            );

            var domainEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                Assert.Single(aggregate.DomainEvents)
            );

            Assert.Same(
                aggregate.Id,
                domainEvent.PendingRegistrationId
            );

            Assert.Same(
                aggregate.Login,
                domainEvent.Login
            );

            Assert.Equal(
                now,
                domainEvent.OccurredOn
            );
        }

        [Fact]
        public void Refresh_SamePasswordInstance_RenewsFlow()
        {
            var password = CreatePassword();
            var aggregate = RestoreAggregate(password: password);
            var originalTokenValue = aggregate.RegistrationFlowToken.Value;
            var now = T0.AddMinutes(10);

            aggregate.Refresh(
                password,
                now
            );

            Assert.Same(
                password,
                aggregate.Password
            );

            Assert.NotEqual(
                originalTokenValue,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Single(aggregate.DomainEvents);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2)]
        [InlineData(-5)]
        public void Refresh_ProvidedTime_PreservesTimestampAndOffset(int offsetHours)
        {
            var aggregate = RestoreAggregate();
            var originalCreatedAt = aggregate.CreatedAt;
            var now = T0.AddMinutes(15).ToOffset(TimeSpan.FromHours(offsetHours));

            aggregate.Refresh(
                CreateOtherPassword(),
                now
            );

            Assert.Equal(
                originalCreatedAt,
                aggregate.CreatedAt
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.Equal(
                now.Offset,
                aggregate.ExpiresAt.Offset
            );

            var domainEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                Assert.Single(aggregate.DomainEvents)
            );

            Assert.Equal(
                now,
                domainEvent.OccurredOn
            );

            Assert.Equal(
                now.Offset,
                domainEvent.OccurredOn.Offset
            );
        }
        #endregion

        #region Refresh: repeated calls and events
        [Fact]
        public void Refresh_ExistingEvents_AppendsWithoutRemovingThem()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );
            var firstEvent = Assert.Single(aggregate.DomainEvents);

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(10)
            );

            Assert.Equal(
                2,
                aggregate.DomainEvents.Count
            );

            Assert.Same(
                firstEvent,
                aggregate.DomainEvents[0]
            );

            Assert.IsType<UserRegistrationRequestedEvent>(aggregate.DomainEvents[1]);
        }

        [Fact]
        public void Refresh_RepeatedCalls_UseLatestStateAndRecordEachEvent()
        {
            var aggregate = RestoreAggregate();
            var firstPassword = CreatePassword("TEST.HASH.A");
            var secondPassword = CreatePassword("TEST.HASH.B");
            var firstNow = T0.AddMinutes(10);
            var secondNow = T0.AddMinutes(20);

            aggregate.Refresh(
                firstPassword,
                firstNow
            );

            var tokenAfterFirst = aggregate.RegistrationFlowToken.Value;

            aggregate.Refresh(
                secondPassword,
                secondNow
            );

            Assert.Same(
                secondPassword,
                aggregate.Password
            );

            Assert.Equal(
                secondNow.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.NotEqual(
                tokenAfterFirst,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.Equal(
                2,
                aggregate.DomainEvents.Count
            );

            var firstEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                aggregate.DomainEvents[0]
            );

            var secondEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                aggregate.DomainEvents[1]
            );

            Assert.Equal(
                firstNow,
                firstEvent.OccurredOn
            );

            Assert.Equal(
                secondNow,
                secondEvent.OccurredOn
            );
        }

        [Fact]
        public void Refresh_RepeatedCallsAtSameTime_RotateTokenAndRecordEachEvent()
        {
            var aggregate = RestoreAggregate();
            var firstPassword = CreatePassword("TEST.HASH.A");
            var secondPassword = CreatePassword("TEST.HASH.B");
            var now = T0.AddMinutes(10);

            aggregate.Refresh(
                firstPassword,
                now
            );

            var tokenAfterFirst = aggregate.RegistrationFlowToken.Value;

            aggregate.Refresh(
                secondPassword,
                now
            );

            Assert.Same(
                secondPassword,
                aggregate.Password
            );

            Assert.Equal(
                now.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.NotEqual(
                tokenAfterFirst,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.Equal(
                2,
                aggregate.DomainEvents.Count
            );
        }

        // Межа тут — CreatedAt: переданий час може передувати попередньому Refresh.
        // The boundary here is CreatedAt: the supplied time may precede the previous Refresh.
        [Fact]
        public void Refresh_TimeBeforePreviousRefreshButNotBeforeCreation_UsesProvidedTime()
        {
            var aggregate = RestoreAggregate(createdAt: T0);
            var firstPassword = CreatePassword("TEST.HASH.A");
            var secondPassword = CreatePassword("TEST.HASH.B");
            var firstNow = T0.AddMinutes(20);
            var secondNow = T0.AddMinutes(10);

            aggregate.Refresh(
                firstPassword,
                firstNow
            );

            var tokenAfterFirst = aggregate.RegistrationFlowToken.Value;

            aggregate.Refresh(
                secondPassword,
                secondNow
            );

            Assert.Same(
                secondPassword,
                aggregate.Password
            );

            Assert.Equal(
                secondNow.AddHours(1),
                aggregate.ExpiresAt
            );

            Assert.NotEqual(
                tokenAfterFirst,
                aggregate.RegistrationFlowToken.Value
            );

            Assert.Equal(
                2,
                aggregate.DomainEvents.Count
            );

            var firstEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                aggregate.DomainEvents[0]
            );

            var secondEvent = Assert.IsType<UserRegistrationRequestedEvent>(
                aggregate.DomainEvents[1]
            );

            Assert.Equal(
                firstNow,
                firstEvent.OccurredOn
            );

            Assert.Equal(
                secondNow,
                secondEvent.OccurredOn
            );
        }
        #endregion

        #region IsExpired
        [Theory]
        [InlineData(-TimeSpan.TicksPerHour)]
        [InlineData(0)]
        [InlineData(-TimeSpan.TicksPerMinute)]
        [InlineData(-1)]
        public void IsExpired_BeforeExpiration_ReturnsFalse(long ticksFromExpiration)
        {
            var aggregate = RestoreAggregate();

            var pointInTime = ticksFromExpiration switch
            {
                0 => aggregate.CreatedAt,
                -TimeSpan.TicksPerHour => aggregate.CreatedAt.AddMinutes(-1),
                -TimeSpan.TicksPerMinute => aggregate.ExpiresAt.AddMinutes(-1),
                _ => aggregate.ExpiresAt.AddTicks(-1)
            };

            Assert.False(aggregate.IsExpired(pointInTime));
        }

        [Fact]
        public void IsExpired_AtExpiration_ReturnsTrue()
        {
            var aggregate = RestoreAggregate();

            Assert.True(aggregate.IsExpired(aggregate.ExpiresAt));
        }

        [Theory]
        [InlineData(1)]
        [InlineData(TimeSpan.TicksPerMinute)]
        [InlineData(TimeSpan.TicksPerDay)]
        public void IsExpired_AfterExpiration_ReturnsTrue(long ticksAfter)
        {
            var aggregate = RestoreAggregate();

            Assert.True(aggregate.IsExpired(aggregate.ExpiresAt.AddTicks(ticksAfter)));
        }

        [Fact]
        public void IsExpired_DifferentOffsets_ComparesActualInstants()
        {
            var aggregate = RestoreAggregate();

            Assert.False(
                aggregate.IsExpired(
                    aggregate.ExpiresAt.AddTicks(-1).ToOffset(TimeSpan.FromHours(2))
                )
            );

            Assert.True(
                aggregate.IsExpired(
                    aggregate.ExpiresAt.ToOffset(TimeSpan.FromHours(-5))
                )
            );

            Assert.True(
                aggregate.IsExpired(
                    aggregate.ExpiresAt.AddTicks(1).ToOffset(TimeSpan.FromHours(-5))
                )
            );
        }

        [Fact]
        public void IsExpired_RepeatedQueries_DoNotChangeState()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var expectedId = aggregate.Id;
            var expectedLogin = aggregate.Login;
            var expectedPassword = aggregate.Password;
            var expectedToken = aggregate.RegistrationFlowToken;
            var expectedTokenValue = expectedToken.Value;
            var expectedCreatedAt = aggregate.CreatedAt;
            var expectedExpiresAt = aggregate.ExpiresAt;
            var expectedStatus = aggregate.Status;
            var expectedEvents = aggregate.DomainEvents.Cast<object>().ToArray();

            Assert.False(aggregate.IsExpired(expectedExpiresAt.AddTicks(-1)));
            Assert.True(aggregate.IsExpired(expectedExpiresAt));
            Assert.False(aggregate.IsExpired(expectedExpiresAt.AddTicks(-1)));

            AssertUnchangedState(
                aggregate,
                expectedId,
                expectedLogin,
                expectedPassword,
                expectedToken,
                expectedTokenValue,
                expectedCreatedAt,
                expectedExpiresAt,
                expectedStatus,
                expectedEvents
            );
        }

        [Fact]
        public void IsExpired_AfterRefresh_UsesNewExpiration()
        {
            var aggregate = RestoreAggregate(
                createdAt: T0,
                expiresAt: T0.AddHours(1)
            );

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(30)
            );

            Assert.False(aggregate.IsExpired(T0.AddHours(1)));
            Assert.True(aggregate.IsExpired(T0.AddMinutes(30).AddHours(1)));
        }
        #endregion

        #region IsExpired: processing status
        // Стан обробки не замінює перевірку часу та не змінюється від запиту.
        // Processing state does not replace the time check and remains unchanged by the query.
        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void IsExpired_AnyProcessingStatus_UsesExpirationWithoutChangingStatus(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var expiresAt = aggregate.ExpiresAt;

            Assert.False(aggregate.IsExpired(expiresAt.AddTicks(-1)));

            Assert.Equal(
                status,
                aggregate.Status
            );

            Assert.True(aggregate.IsExpired(expiresAt));

            Assert.Equal(
                status,
                aggregate.Status
            );

            Assert.True(aggregate.IsExpired(expiresAt.AddTicks(1)));

            Assert.Equal(
                status,
                aggregate.Status
            );

            Assert.Empty(aggregate.DomainEvents);
            Assert.Empty(aggregate.AggregateChanges);
        }
        #endregion

        #region Restoration round trips
        [Fact]
        public void CreateThenRestore_PreservesStateWithoutRecordingEvents()
        {
            var created = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var restored = UserPendingRegistration.Restore(
                created.Id,
                created.Login,
                created.Password,
                created.RegistrationFlowToken,
                created.CreatedAt,
                created.ExpiresAt,
                created.Status
            );

            Assert.Equal(
                created.Id.Value,
                restored.Id.Value
            );

            Assert.Same(
                created.Login,
                restored.Login
            );

            Assert.Same(
                created.Password,
                restored.Password
            );

            Assert.Same(
                created.RegistrationFlowToken,
                restored.RegistrationFlowToken
            );

            Assert.Equal(
                created.CreatedAt,
                restored.CreatedAt
            );

            Assert.Equal(
                created.ExpiresAt,
                restored.ExpiresAt
            );

            Assert.Equal(
                created.Status,
                restored.Status
            );

            Assert.Empty(restored.DomainEvents);
            Assert.Empty(restored.AggregateChanges);
            Assert.Single(created.DomainEvents);
        }

        [Fact]
        public void RefreshThenRestore_PreservesLatestFlowWithoutRecordingEvents()
        {
            var created = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );
            var refreshedPassword = CreateOtherPassword();
            var refreshAt = T0.AddMinutes(10);

            created.Refresh(
                refreshedPassword,
                refreshAt
            );

            var restored = UserPendingRegistration.Restore(
                created.Id,
                created.Login,
                created.Password,
                created.RegistrationFlowToken,
                created.CreatedAt,
                created.ExpiresAt,
                created.Status
            );

            Assert.Same(
                refreshedPassword,
                restored.Password
            );

            Assert.Equal(
                created.RegistrationFlowToken.Value,
                restored.RegistrationFlowToken.Value
            );

            Assert.Equal(
                T0,
                restored.CreatedAt
            );

            Assert.Equal(
                refreshAt.AddHours(1),
                restored.ExpiresAt
            );

            Assert.Equal(
                created.Status,
                restored.Status
            );

            Assert.Empty(restored.DomainEvents);
        }
        #endregion

        #region Timestamp limits
        [Fact]
        public void Create_BoundaryTimestampsWithinRange_Succeeds()
        {
            var min = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                DateTimeOffset.MinValue
            );
            var nearMaxTime = DateTimeOffset.MaxValue.AddHours(-1);

            var nearMax = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                nearMaxTime
            );

            Assert.Equal(
                DateTimeOffset.MinValue,
                min.CreatedAt
            );

            Assert.Equal(
                DateTimeOffset.MinValue.AddHours(1),
                min.ExpiresAt
            );

            Assert.Equal(
                nearMaxTime,
                nearMax.CreatedAt
            );

            Assert.Equal(
                DateTimeOffset.MaxValue,
                nearMax.ExpiresAt
            );
        }

        [Theory]
        [InlineData(1)]
        [InlineData(0)]
        public void Create_ExpirationWouldOverflow_ThrowsArgumentOutOfRangeException(
            int ticksFromLimit)
        {
            var now = ticksFromLimit == 0
                ? DateTimeOffset.MaxValue
                : DateTimeOffset.MaxValue.AddHours(-1).AddTicks(1);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                UserPendingRegistration.Create(
                    CreateEmailLogin(),
                    CreatePassword(),
                    now
                )
            );
        }

        [Fact]
        public void Refresh_ExpirationWouldOverflow_ThrowsArgumentOutOfRangeException()
        {
            // Потік ще чинний: перевіряємо саме переповнення нової дати.
            // Keep the flow unexpired to reach the new expiration overflow.
            var aggregate = RestoreAggregate(
                createdAt: DateTimeOffset.MaxValue.AddHours(-2),
                expiresAt: DateTimeOffset.MaxValue
            );
            var overflowTime = DateTimeOffset.MaxValue.AddHours(-1).AddTicks(1);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                aggregate.Refresh(CreateOtherPassword(), overflowTime)
            );
        }
        #endregion

        #region Status transitions: helpers
        // Знімок перевіряє, що перехід змінює лише статус, зберігаючи поля та події.
        // The snapshot verifies that a transition changes only the status, preserving fields and events.
        private sealed record RegistrationStateSnapshot(
            UserPendingRegistrationId Id,
            Login Login,
            Password Password,
            RegistrationFlowToken Token,
            string TokenValue,
            DateTimeOffset CreatedAt,
            DateTimeOffset ExpiresAt,
            PendingRegistrationStatus Status,
            object[] Events);

        private static RegistrationStateSnapshot CaptureStateSnapshot(UserPendingRegistration aggregate)
            => new(
                aggregate.Id,
                aggregate.Login,
                aggregate.Password,
                aggregate.RegistrationFlowToken,
                aggregate.RegistrationFlowToken.Value,
                aggregate.CreatedAt,
                aggregate.ExpiresAt,
                aggregate.Status,
                aggregate.DomainEvents.Cast<object>().ToArray()
            );

        private static void AssertStateSnapshot(
            UserPendingRegistration aggregate,
            RegistrationStateSnapshot expected,
            PendingRegistrationStatus? expectedStatus = null)
        {
            AssertUnchangedState(
                aggregate,
                expected.Id,
                expected.Login,
                expected.Password,
                expected.Token,
                expected.TokenValue,
                expected.CreatedAt,
                expected.ExpiresAt,
                expectedStatus ?? expected.Status,
                expected.Events
            );
        }

        private static Result InvokeStatusTransition(
            UserPendingRegistration aggregate,
            bool startProcessing,
            RegistrationFlowToken token,
            DateTimeOffset now)
            => startProcessing
                ? aggregate.StartProcessing(token, now)
                : aggregate.ReturnToActive(token, now);

        private static void AssertTransitionFailure(
            Result result,
            string expectedCode,
            ErrorType expectedType,
            string expectedMessage)
        {
            Assert.True(result.IsFailure);

            var error = Assert.Single(result.Errors);

            Assert.Equal(
                expectedCode,
                error.Code
            );

            Assert.Equal(
                expectedType,
                error.ErrorType
            );

            Assert.Equal(
                expectedMessage,
                error.Message
            );
        }

        private static void AssertInvalidFlowTokenFailure(Result result)
        {
            AssertTransitionFailure(
                result,
                "PENDING_REGISTRATION.INVALID_FLOW_TOKEN",
                ErrorType.Forbidden,
                "Pending registration operation failed for type 'UserPendingRegistration': " +
                "the provided flow token does not match the current flow."
            );
        }

        private static void AssertExpiredRegistrationFailure(Result result)
        {
            AssertTransitionFailure(
                result,
                "PENDING_REGISTRATION.EXPIRED_REGISTRATION",
                ErrorType.Forbidden,
                "Pending registration processing failed for type 'UserPendingRegistration': " +
                "the registration flow has expired."
            );
        }

        private static void AssertInvalidStatusTransitionFailure(
            Result result,
            PendingRegistrationStatus currentStatus,
            PendingRegistrationStatus targetStatus)
        {
            AssertTransitionFailure(
                result,
                "PENDING_REGISTRATION.INVALID_STATUS_TRANSITION",
                ErrorType.Conflict,
                "Pending registration status transition failed for type 'UserPendingRegistration': " +
                $"transition from '{currentStatus}' to '{targetStatus}' is not allowed."
            );
        }
        #endregion

        #region StartProcessing
        [Theory]
        [InlineData(true, false)]
        [InlineData(true, true)]
        [InlineData(false, false)]
        [InlineData(false, true)]
        public void StartProcessing_ActiveFlow_ChangesOnlyStatus(
            bool useEmailLogin,
            bool reparseToken)
        {
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var aggregate = UserPendingRegistration.Create(
                login,
                CreatePassword(),
                T0
            );
            var before = CaptureStateSnapshot(aggregate);
            var token = reparseToken
                ? RegistrationFlowToken.Parse(before.TokenValue).Value
                : before.Token;

            if (reparseToken)
            {
                Assert.NotSame(
                    before.Token,
                    token
                );
            }

            var result = aggregate.StartProcessing(
                token,
                T0.AddMinutes(10)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Processing
            );
        }

        [Fact]
        public void StartProcessing_RestoredActiveFlow_DoesNotRecordEventsOrAggregateChanges()
        {
            var aggregate = RestoreAggregate();
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.StartProcessing(
                before.Token,
                T0.AddMinutes(10)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Processing
            );

            Assert.Empty(aggregate.DomainEvents);
            Assert.Empty(aggregate.AggregateChanges);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(TimeSpan.TicksPerHour - 1)]
        public void StartProcessing_AtCreationOrImmediatelyBeforeExpiration_Succeeds(long ticksAfterCreation)
        {
            var aggregate = RestoreAggregate();
            var before = CaptureStateSnapshot(aggregate);
            var now = T0.AddTicks(ticksAfterCreation);

            var result = aggregate.StartProcessing(
                before.Token,
                now
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Processing
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active, 0L)]
        [InlineData(PendingRegistrationStatus.Active, 1L)]
        [InlineData(PendingRegistrationStatus.Active, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Processing, 0L)]
        [InlineData(PendingRegistrationStatus.Processing, 1L)]
        [InlineData(PendingRegistrationStatus.Processing, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Completed, 0L)]
        [InlineData(PendingRegistrationStatus.Completed, 1L)]
        [InlineData(PendingRegistrationStatus.Completed, TimeSpan.TicksPerDay)]
        public void StartProcessing_ExpiredFlow_ReturnsFailureWithoutChangingState(
            PendingRegistrationStatus status,
            long ticksAfterExpiration)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);
            var now = before.ExpiresAt.AddTicks(ticksAfterExpiration);

            var result = aggregate.StartProcessing(
                before.Token,
                now
            );

            AssertExpiredRegistrationFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void StartProcessing_NonActiveStatus_ReturnsConflictWithoutChangingState(
            PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.StartProcessing(
                before.Token,
                T0.AddMinutes(10)
            );

            AssertInvalidStatusTransitionFailure(
                result,
                status,
                PendingRegistrationStatus.Processing
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void StartProcessing_DifferentToken_ReturnsFailureWithoutChangingState(
            PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.StartProcessing(
                CreateFixedToken(1),
                T0.AddMinutes(10)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Fact]
        public void StartProcessing_DifferentTokenAndExpiredFlow_ReportsTokenMismatch()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.StartProcessing(
                CreateFixedToken(1),
                before.ExpiresAt
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }
        #endregion

        #region ReturnToActive
        [Theory]
        [InlineData(true, false)]
        [InlineData(true, true)]
        [InlineData(false, false)]
        [InlineData(false, true)]
        public void ReturnToActive_ProcessingFlow_ChangesOnlyStatus(
            bool useEmailLogin,
            bool reparseToken)
        {
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var aggregate = RestoreAggregate(
                login: login,
                status: PendingRegistrationStatus.Processing
            );

            var before = CaptureStateSnapshot(aggregate);

            var token = reparseToken
                ? RegistrationFlowToken.Parse(before.TokenValue).Value
                : before.Token;

            if (reparseToken)
            {
                Assert.NotSame(
                    before.Token,
                    token
                );
            }

            var result = aggregate.ReturnToActive(
                token,
                T0.AddMinutes(10)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );
        }

        // Повернення статусу не поновлює строк: прострочений потік не можна знову обробляти.
        // Resetting the status does not renew the lifetime: an expired flow cannot start processing again.
        [Theory]
        [InlineData(0L)]
        [InlineData(1L)]
        [InlineData(TimeSpan.TicksPerDay)]
        public void ReturnToActive_ExpiredProcessingFlow_DoesNotExtendLifetimeOrAllowAnotherStart(
            long ticksAfterExpiration)
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);
            var now = before.ExpiresAt.AddTicks(ticksAfterExpiration);

            var result = aggregate.ReturnToActive(before.Token, now);

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );

            Assert.True(aggregate.IsExpired(now));

            var retryResult = aggregate.StartProcessing(
                before.Token,
                now
            );

            AssertExpiredRegistrationFailure(retryResult);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void ReturnToActive_NonProcessingStatus_ReturnsConflictWithoutChangingState(
            PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.ReturnToActive(
                before.Token,
                T0.AddMinutes(10)
            );

            AssertInvalidStatusTransitionFailure(
                result,
                status,
                PendingRegistrationStatus.Active
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void ReturnToActive_DifferentToken_ReturnsFailureWithoutChangingState(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.ReturnToActive(
                CreateFixedToken(1),
                T0.AddMinutes(10)
            );

            AssertInvalidFlowTokenFailure(result);
            AssertStateSnapshot(
                aggregate,
                before
            );
        }
        #endregion

        #region Status transitions: arguments and token comparison
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void StatusTransition_NullToken_ThrowsWithoutChangingState(bool startProcessing)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                InvokeStatusTransition(
                    aggregate,
                    startProcessing,
                    null!,
                    T0.AddMinutes(10)
                )
            );

            AssertEmptyValueException(
                exception,
                "registrationFlowToken",
                "Update"
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(true, -1L)]
        [InlineData(true, -TimeSpan.TicksPerMinute)]
        [InlineData(false, -1L)]
        [InlineData(false, -TimeSpan.TicksPerMinute)]
        public void StatusTransition_TimeBeforeCreation_ThrowsWithoutChangingState(
            bool startProcessing,
            long ticksBeforeCreation)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);
            var now = T0.AddTicks(ticksBeforeCreation);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                InvokeStatusTransition(
                    aggregate,
                    startProcessing,
                    before.Token,
                    now
                )
            );

            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.DataInconsistency,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "now",
                exception.Context["Field"]
            );

            Assert.Equal(
                "Update",
                exception.Context["Operation"]
            );

            Assert.Equal(
                "DateTimeOffset",
                exception.Context["ValueType"]
            );

            Assert.Equal(
                "CreatedAt",
                exception.Context["Custom_MinimumField"]
            );

            Assert.Equal(
                T0,
                exception.Context["Custom_MinimumValue"]
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void StatusTransition_NullTokenAndEarlierTime_ReportsToken(bool startProcessing)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                InvokeStatusTransition(
                    aggregate,
                    startProcessing,
                    null!,
                    T0.AddTicks(-1)
                )
            );

            AssertEmptyValueException(
                exception,
                "registrationFlowToken",
                "Update"
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void StatusTransition_DifferentTokenAndEarlierTime_ReportsTime(bool startProcessing)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                InvokeStatusTransition(
                    aggregate,
                    startProcessing,
                    CreateFixedToken(1),
                    T0.AddTicks(-1)
                )
            );

            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE",
                exception.ExceptionCode
            );

            Assert.Equal(
                "now",
                exception.Context["Field"]
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(true, 2)]
        [InlineData(true, -5)]
        [InlineData(false, 2)]
        [InlineData(false, -5)]
        public void StatusTransition_AtCreationInstantWithDifferentOffset_Succeeds(
            bool startProcessing,
            int offsetHours)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var expectedStatus = startProcessing
                ? PendingRegistrationStatus.Processing
                : PendingRegistrationStatus.Active;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);
            var now = T0.ToOffset(TimeSpan.FromHours(offsetHours));

            var result = InvokeStatusTransition(
                aggregate,
                startProcessing,
                before.Token,
                now
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                expectedStatus
            );
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void StatusTransition_CaseChangedToken_ReturnsFailureWithoutChangingState(bool startProcessing)
        {
            var status = startProcessing
                ? PendingRegistrationStatus.Active
                : PendingRegistrationStatus.Processing;

            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            Assert.StartsWith(
                "A",
                before.TokenValue
            );

            var differentTokenResult = RegistrationFlowToken.Parse("a" + before.TokenValue[1..]);

            Assert.True(differentTokenResult.IsSuccess);

            var result = InvokeStatusTransition(
                aggregate,
                startProcessing,
                differentTokenResult.Value,
                T0.AddMinutes(10)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }
        #endregion

        #region Status transitions: retries and refreshed flows
        [Fact]
        public void ReturnToActive_AfterFailedAttempt_AllowsAnotherStartWithTheSameFlowToken()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var before = CaptureStateSnapshot(aggregate);

            var firstResult = aggregate.StartProcessing(
                before.Token,
                T0.AddMinutes(1)
            );

            Assert.True(firstResult.IsSuccess);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Processing
            );

            var resetResult = aggregate.ReturnToActive(
                before.Token,
                T0.AddMinutes(2)
            );

            Assert.True(resetResult.IsSuccess);
            Assert.Empty(resetResult.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );

            var retryResult = aggregate.StartProcessing(
                before.Token,
                T0.AddMinutes(3)
            );

            Assert.True(retryResult.IsSuccess);
            Assert.Empty(retryResult.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Processing
            );
        }

        [Fact]
        public void StartProcessing_TokenFromBeforeRefresh_CannotStartTheNewFlow()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var oldToken = aggregate.RegistrationFlowToken;

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(1)
            );

            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.StartProcessing(
                oldToken,
                T0.AddMinutes(2)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        // Після Refresh інший потік може знову бути Processing з тим самим ID сутності.
        // After Refresh, another flow can be Processing again under the same entity ID.
        [Fact]
        public void ReturnToActive_TokenFromBeforeRefresh_CannotResetTheNewProcessingFlow()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var oldToken = aggregate.RegistrationFlowToken;

            var oldStartResult = aggregate.StartProcessing(
                oldToken,
                T0.AddMinutes(1)
            );

            Assert.True(oldStartResult.IsSuccess);

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(2)
            );

            var newStartResult = aggregate.StartProcessing(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(3)
            );

            Assert.True(newStartResult.IsSuccess);

            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.ReturnToActive(
                oldToken,
                T0.AddMinutes(4)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );

            Assert.Equal(
                PendingRegistrationStatus.Processing,
                aggregate.Status
            );
        }
        #endregion

        #region Complete
        [Theory]
        [InlineData(true, false)]
        [InlineData(true, true)]
        [InlineData(false, false)]
        [InlineData(false, true)]
        public void Complete_ProcessingFlow_ChangesOnlyStatus(
            bool useEmailLogin,
            bool reparseToken)
        {
            var login = useEmailLogin ? CreateEmailLogin() : CreatePhoneLogin();
            var aggregate = RestoreAggregate(
                login: login,
                status: PendingRegistrationStatus.Processing
            );
            var before = CaptureStateSnapshot(aggregate);
            var token = reparseToken
                ? RegistrationFlowToken.Parse(before.TokenValue).Value
                : before.Token;

            if (reparseToken)
            {
                Assert.NotSame(
                    before.Token,
                    token
                );
            }

            var result = aggregate.Complete(
                token,
                T0.AddMinutes(10)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Completed
            );
        }

        [Fact]
        public void Complete_CreatedAndStartedFlow_PreservesExistingDomainEvents()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var startResult = aggregate.StartProcessing(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(1)
            );

            Assert.True(startResult.IsSuccess);
            Assert.Single(aggregate.DomainEvents);

            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                before.Token,
                T0.AddMinutes(2)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Completed
            );
        }

        [Fact]
        public void Complete_RefreshedAndRestartedFlow_PreservesLatestCredentialsTokenAndEvents()
        {
            var aggregate = UserPendingRegistration.Create(
                CreateEmailLogin(),
                CreatePassword(),
                T0
            );

            var firstStart = aggregate.StartProcessing(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(1)
            );

            Assert.True(firstStart.IsSuccess);

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(2)
            );

            var secondStart = aggregate.StartProcessing(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(3)
            );

            Assert.True(secondStart.IsSuccess);

            Assert.Equal(
                2,
                aggregate.DomainEvents.Count
            );

            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                before.Token,
                T0.AddMinutes(4)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Completed
            );
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(1L)]
        [InlineData(TimeSpan.TicksPerHour - 1)]
        public void Complete_AtCreationOrBeforeExpiration_Succeeds(long ticksAfterCreation)
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                before.Token,
                T0.AddTicks(ticksAfterCreation)
            );

            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Completed
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Complete_NonProcessingStatus_ReturnsConflictWithoutChangingState(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                before.Token,
                T0.AddMinutes(10)
            );

            AssertInvalidStatusTransitionFailure(
                result,
                status,
                PendingRegistrationStatus.Completed
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        // Прострочення перевіряється до допустимості переходу стану.
        // Expiration is checked before validating the source status.
        [Theory]
        [InlineData(PendingRegistrationStatus.Active, 0L)]
        [InlineData(PendingRegistrationStatus.Active, 1L)]
        [InlineData(PendingRegistrationStatus.Active, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Processing, 0L)]
        [InlineData(PendingRegistrationStatus.Processing, 1L)]
        [InlineData(PendingRegistrationStatus.Processing, TimeSpan.TicksPerDay)]
        [InlineData(PendingRegistrationStatus.Completed, 0L)]
        [InlineData(PendingRegistrationStatus.Completed, 1L)]
        [InlineData(PendingRegistrationStatus.Completed, TimeSpan.TicksPerDay)]
        public void Complete_ExpiredFlow_ReturnsFailureWithoutChangingState(
            PendingRegistrationStatus status,
            long ticksAfterExpiration)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);
            var now = before.ExpiresAt.AddTicks(ticksAfterExpiration);

            var result = aggregate.Complete(
                before.Token,
                now
            );

            AssertExpiredRegistrationFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Complete_DifferentToken_ReturnsFailureWithoutChangingState(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                CreateFixedToken(1),
                T0.AddMinutes(10)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Complete_DifferentTokenAndExpiredFlow_ReportsTokenMismatch(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                CreateFixedToken(1),
                before.ExpiresAt
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(PendingRegistrationStatus.Active)]
        [InlineData(PendingRegistrationStatus.Processing)]
        [InlineData(PendingRegistrationStatus.Completed)]
        public void Complete_NullToken_ThrowsWithoutChangingState(PendingRegistrationStatus status)
        {
            var aggregate = RestoreAggregate(status: status);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Complete(
                    null!,
                    T0.AddMinutes(10)
                )
            );

            AssertEmptyValueException(
                exception,
                "registrationFlowToken",
                "Update"
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(-1L)]
        [InlineData(-TimeSpan.TicksPerMinute)]
        public void Complete_TimeBeforeCreation_ThrowsWithoutChangingState(long ticksBeforeCreation)
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);
            var now = T0.AddTicks(ticksBeforeCreation);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Complete(
                    before.Token,
                    now
                )
            );

            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE",
                exception.ExceptionCode
            );

            Assert.Equal(
                ExceptionType.DataInconsistency,
                exception.ExceptionType
            );

            Assert.Equal(
                "Domain",
                exception.Context["Layer"]
            );

            Assert.Equal(
                "UserPendingRegistration",
                exception.Context["Type"]
            );

            Assert.Equal(
                "now",
                exception.Context["Field"]
            );

            Assert.Equal(
                "Update",
                exception.Context["Operation"]
            );

            Assert.Equal(
                "DateTimeOffset",
                exception.Context["ValueType"]
            );

            Assert.Equal(
                "CreatedAt",
                exception.Context["Custom_MinimumField"]
            );

            Assert.Equal(
                T0,
                exception.Context["Custom_MinimumValue"]
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Fact]
        public void Complete_NullTokenAndEarlierTime_ReportsToken()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Complete(
                    null!,
                    T0.AddTicks(-1)
                )
            );

            AssertEmptyValueException(
                exception,
                "registrationFlowToken",
                "Update"
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Fact]
        public void Complete_DifferentTokenAndEarlierTime_ReportsTime()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);

            var exception = Assert.Throws<DomainDataInconsistencyException>(() =>
                aggregate.Complete(
                    CreateFixedToken(1),
                    T0.AddTicks(-1)
                )
            );

            Assert.Equal(
                "DOMAIN.DATA_INCONSISTENCY.OUT_OF_RANGE",
                exception.ExceptionCode
            );

            Assert.Equal(
                "now",
                exception.Context["Field"]
            );

            Assert.Equal(
                "Update",
                exception.Context["Operation"]
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Theory]
        [InlineData(2)]
        [InlineData(-5)]
        public void Complete_DifferentOffsets_UsesActualInstants(int offsetHours)
        {
            var offset = TimeSpan.FromHours(offsetHours);
            var valid = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var beforeValid = CaptureStateSnapshot(valid);

            var success = valid.Complete(
                beforeValid.Token,
                beforeValid.ExpiresAt.AddTicks(-1).ToOffset(offset)
            );

            Assert.True(success.IsSuccess);
            Assert.Empty(success.Errors);

            AssertStateSnapshot(
                valid,
                beforeValid,
                PendingRegistrationStatus.Completed
            );

            var expired = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var beforeExpired = CaptureStateSnapshot(expired);

            var failure = expired.Complete(
                beforeExpired.Token,
                beforeExpired.ExpiresAt.ToOffset(offset)
            );

            AssertExpiredRegistrationFailure(failure);

            AssertStateSnapshot(
                expired,
                beforeExpired
            );
        }

        // Попередня спроба не може завершити новий потік навіть за того самого ID і Processing.
        // An earlier attempt cannot complete a renewed flow even when its ID and Processing status are unchanged.
        [Fact]
        public void Complete_AfterRefresh_OldTokenCannotCompleteNewProcessingFlow()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var oldToken = aggregate.RegistrationFlowToken;

            aggregate.Refresh(
                CreateOtherPassword(),
                T0.AddMinutes(1)
            );

            var newStart = aggregate.StartProcessing(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(2)
            );

            Assert.True(newStart.IsSuccess);

            Assert.NotEqual(
                oldToken.Value,
                aggregate.RegistrationFlowToken.Value
            );

            var before = CaptureStateSnapshot(aggregate);

            var result = aggregate.Complete(
                oldToken,
                T0.AddMinutes(3)
            );

            AssertInvalidFlowTokenFailure(result);

            AssertStateSnapshot(
                aggregate,
                before
            );

            Assert.Equal(
                PendingRegistrationStatus.Processing,
                aggregate.Status
            );
        }

        [Fact]
        public void Complete_AlreadyCompletedFlow_CannotCompleteAgain()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var firstResult = aggregate.Complete(
                aggregate.RegistrationFlowToken,
                T0.AddMinutes(1)
            );

            Assert.True(firstResult.IsSuccess);

            var before = CaptureStateSnapshot(aggregate);

            var repeatedResult = aggregate.Complete(
                before.Token,
                T0.AddMinutes(2)
            );

            AssertInvalidStatusTransitionFailure(
                repeatedResult,
                PendingRegistrationStatus.Completed,
                PendingRegistrationStatus.Completed
            );

            AssertStateSnapshot(
                aggregate,
                before
            );
        }

        [Fact]
        public void Complete_AfterReturnToActive_RequiresAnotherStart()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var token = aggregate.RegistrationFlowToken;
            var returnResult = aggregate.ReturnToActive(
                token,
                T0.AddMinutes(1)
            );

            Assert.True(returnResult.IsSuccess);

            var before = CaptureStateSnapshot(aggregate);

            var prematureResult = aggregate.Complete(
                token,
                T0.AddMinutes(2)
            );

            AssertInvalidStatusTransitionFailure(
                prematureResult,
                PendingRegistrationStatus.Active,
                PendingRegistrationStatus.Completed
            );

            AssertStateSnapshot(
                aggregate,
                before
            );

            var retryStart = aggregate.StartProcessing(
                token,
                T0.AddMinutes(3)
            );

            Assert.True(retryStart.IsSuccess);

            var completion = aggregate.Complete(
                token,
                T0.AddMinutes(4)
            );

            Assert.True(completion.IsSuccess);
            Assert.Empty(completion.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Completed
            );
        }

        [Fact]
        public void Complete_ExpiredProcessingFlow_CanStillReturnToActiveAfterFailure()
        {
            var aggregate = RestoreAggregate(status: PendingRegistrationStatus.Processing);
            var before = CaptureStateSnapshot(aggregate);

            var completion = aggregate.Complete(
                before.Token,
                before.ExpiresAt
            );

            AssertExpiredRegistrationFailure(completion);

            AssertStateSnapshot(
                aggregate,
                before
            );

            var returnResult = aggregate.ReturnToActive(
                before.Token,
                before.ExpiresAt
            );

            Assert.True(returnResult.IsSuccess);
            Assert.Empty(returnResult.Errors);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );

            var retryStart = aggregate.StartProcessing(
                before.Token,
                before.ExpiresAt
            );

            AssertExpiredRegistrationFailure(retryStart);

            AssertStateSnapshot(
                aggregate,
                before,
                PendingRegistrationStatus.Active
            );
        }

        [Theory]
        [InlineData(5)]
        [InlineData(120)]
        public void Complete_CustomPersistedExpiration_UsesStoredBoundary(int lifetimeMinutes)
        {
            var expiresAt = T0.AddMinutes(lifetimeMinutes);

            var valid = RestoreAggregate(
                expiresAt: expiresAt,
                status: PendingRegistrationStatus.Processing
            );

            var beforeValid = CaptureStateSnapshot(valid);

            var success = valid.Complete(
                beforeValid.Token,
                expiresAt.AddTicks(-1)
            );

            Assert.True(success.IsSuccess);
            Assert.Empty(success.Errors);

            AssertStateSnapshot(
                valid,
                beforeValid,
                PendingRegistrationStatus.Completed
            );

            var expired = RestoreAggregate(
                expiresAt: expiresAt,
                status: PendingRegistrationStatus.Processing
            );

            var beforeExpired = CaptureStateSnapshot(expired);

            var failure = expired.Complete(
                beforeExpired.Token,
                expiresAt
            );

            AssertExpiredRegistrationFailure(failure);

            AssertStateSnapshot(
                expired,
                beforeExpired
            );
        }
        #endregion
    }
}
