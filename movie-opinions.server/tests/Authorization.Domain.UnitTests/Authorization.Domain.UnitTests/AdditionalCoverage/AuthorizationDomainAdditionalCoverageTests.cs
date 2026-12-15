using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.EmailUser.Errors;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Errors;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.AggregateChanges.RefreshTokens;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersDeletion.Enums;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects;
using Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Errors;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.UnitTests.AdditionalCoverage
{
    /// <summary>
    /// Доповнює основний набір тестів перевірками досяжних прогалин покриття.
    /// Файл можна додати до Authorization.Domain.UnitTests без зміни інших тестів.
    ///
    /// (Supplements the main suite with tests for reachable coverage gaps.
    /// The file can be added to Authorization.Domain.UnitTests without changing other tests.)
    /// </summary>
    public class AuthorizationDomainAdditionalCoverageTests
    {
        #region Fixtures
        private static readonly DateTimeOffset T0 = new(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);

        // Використовуються справжні доменні фабрики; системний годинник не задає час сценарію.
        // Actual domain factories are used; the system clock does not determine scenario timestamps.
        private static User RestoreUser()
        {
            var login = Login.From(Email.Restore("coverage@example.com"));
            var password = Password.Restore(PasswordHash.Restore("TEST.HASH"));

            return User.Restore(
                UserId.Create(),
                T0,
                login,
                password,
                Role.User,
                null,
                null,
                0,
                Array.Empty<UserRestriction>(),
                Array.Empty<UserRestrictionSession>(),
                Array.Empty<UserRefreshToken>(),
                null,
                null,
                null
            );
        }

        private static UserRefreshToken CreateRefreshToken(User user)
            => UserRefreshToken.Create(
                user.Id,
                DeviceInfo.Restore(DeviceType.Desktop, "Windows 11", "Chrome", "Laptop"),
                IpAddress.Restore("192.0.2.1"),
                T0
            );
        #endregion

        #region Deletion state and graph consistency
        [Theory]
        [InlineData(DeletionStatus.Deleted, false)]
        [InlineData(DeletionStatus.Restored, false)]
        [InlineData(DeletionStatus.PermanentlyDeleted, true)]
        public void IsPermanentlyDeleted_DefinedStatus_ReturnsExpectedValueWithoutChangingState(
            DeletionStatus status,
            bool expected)
        {
            var user = RestoreUser();
            var deadline = T0.AddDays(30);
            DateTimeOffset? restoredAt = status == DeletionStatus.Restored ? T0.AddDays(1) : null;
            DateTimeOffset? updatedAt = status switch
            {
                DeletionStatus.Restored => restoredAt,
                DeletionStatus.PermanentlyDeleted => deadline,
                _ => null
            };

            var deletion = UserDeletion.Restore(
                UserDeletionId.Create(),
                user.Id,
                user.Login,
                DeletionReason.Create(null).Value,
                T0,
                deadline,
                restoredAt,
                status,
                updatedAt
            );

            Assert.Equal(expected, deletion.IsPermanentlyDeleted);
            Assert.Equal(status, deletion.Status);
            Assert.Equal(restoredAt, deletion.RestoredAt);
            Assert.Equal(updatedAt, deletion.UpdatedAt);
            Assert.Empty(deletion.DomainEvents);
            Assert.Empty(deletion.AggregateChanges);
        }

        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        [InlineData(true, true)]
        public void Restore_DeletionWithCurrentTokenOrDifferentLogin_RejectsInconsistentGraph(
            bool hasCurrentToken,
            bool differentLogin)
        {
            var user = RestoreUser();
            var token = CreateRefreshToken(user);
            var deletedAt = T0.AddMinutes(1);
            var deletion = UserDeletion.Create(user.Id, user.Login, deletedAt, DeletionReason.Create(null).Value);
            var currentLogin = differentLogin ? Login.From(Email.Restore("changed@example.com")) : user.Login;
            var tokens = hasCurrentToken ? new[] { token } : Array.Empty<UserRefreshToken>();

            var exception = Assert.Throws<DomainInvariantViolationException>(
                () => User.Restore(
                    user.Id,
                    user.CreatedAt,
                    currentLogin,
                    user.Password,
                    user.Role,
                    deletedAt,
                    null,
                    0,
                    user.Restrictions,
                    user.RestrictionSessions,
                    tokens,
                    null,
                    deletion,
                    null
                )
            );

            Assert.Equal("Restore", exception.Context["Operation"]);
            Assert.Equal(DeletionStatus.Deleted, deletion.Status);
            Assert.Null(deletion.UpdatedAt);
            Assert.Null(deletion.RestoredAt);
            Assert.Equal(TokenStatus.Active, token.TokenStatus);
            Assert.Null(token.ConsumedAt);
            Assert.Null(token.RevokedAt);
            Assert.Empty(user.DomainEvents);
            Assert.Empty(user.AggregateChanges);
        }
        #endregion

        #region Aggregate refresh token expiration
        [Theory]
        [InlineData(-1L)]
        [InlineData(0L)]
        [InlineData(1L)]
        public void ExpireRefreshToken_DeadlineBoundary_RejectsEarlyCallOrRecordsExactExpiration(long delta)
        {
            var initial = RestoreUser();
            var token = CreateRefreshToken(initial);

            var user = User.Restore(
                initial.Id,
                initial.CreatedAt,
                initial.Login,
                initial.Password,
                initial.Role,
                T0,
                null,
                0,
                initial.Restrictions,
                initial.RestrictionSessions,
                new[] { token },
                null,
                null,
                null
            );

            var now = token.ExpiresAt.AddTicks(delta);

            var result = user.ExpireRefreshToken(token.Id, now);

            Assert.Null(token.ConsumedAt);
            Assert.Null(token.RevokedAt);
            Assert.Empty(user.DomainEvents);

            if (delta < 0)
            {
                Assert.True(result.IsFailure);
                var error = Assert.Single(result.Errors);
                Assert.Equal("REFRESH_TOKEN.UNEXPIRED_TOKEN", error.Code);
                Assert.Equal(ErrorType.Forbidden, error.ErrorType);
                Assert.Equal(TokenStatus.Active, token.TokenStatus);
                Assert.Same(token, Assert.Single(user.RefreshTokens));
                Assert.Equal(T0, user.UpdatedAt);
                Assert.Empty(user.AggregateChanges);
                return;
            }

            Assert.True(result.IsSuccess);
            Assert.Equal(TokenStatus.Expired, token.TokenStatus);
            Assert.Empty(user.RefreshTokens);
            Assert.Equal(now, user.UpdatedAt);

            Assert.Collection(
                user.AggregateChanges,
                change =>
                {
                    var update = Assert.IsType<UserRefreshTokenUpdated>(change);
                    Assert.Equal(token.Id, update.RefreshTokenId);
                    Assert.Equal(user.Id, update.UserId);
                    Assert.Equal(TokenStatus.Expired, update.TokenStatus);
                    Assert.Null(update.ConsumedAt);
                    Assert.Null(update.RevokedAt);
                    Assert.Equal(now, update.OccurredOn);
                },
                change =>
                {
                    var update = Assert.IsType<UserUpdated>(change);
                    Assert.Same(user, update.User);
                    Assert.Equal(now, update.OccurredOn);
                }
            );
        }
        #endregion

        #region Error factories
        public static IEnumerable<object[]> TransitionDiagnosticCases()
        {
            foreach (var current in Enum.GetValues<TokenStatus>())
            {
                foreach (var target in Enum.GetValues<TokenStatus>())
                {
                    yield return new object[] { current, target };
                }
            }
        }

        [Theory]
        [MemberData(nameof(TransitionDiagnosticCases))]
        public void InvalidStatusTransition_DiagnosticFactory_PreservesBothStatusesAndOwnerType(
            TokenStatus current, TokenStatus target)
        {
            // Фабрика описує відмову; вона не виконує й не дозволяє сам перехід.
            // The factory describes rejection; it neither executes nor authorizes the transition.
            var error = TokenStatusErrors.InvalidStatusTransition<UserRefreshToken>(current, target);

            Assert.Equal("TOKEN_STATUS.INVALID_STATUS_TRANSITION", error.Code);
            Assert.Equal(ErrorType.Conflict, error.ErrorType);
            Assert.Equal(
                "Refresh token status transition failed for type 'UserRefreshToken': "
                + $"transition from '{current}' to '{target}' is not allowed",
                error.Message
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void TooShortEmailDomain_DiagnosticFactory_PreservesActualAndMinimumLength(int actualLength)
        {
            var error = EmailDomainErrors.TooShortEmailDomain<EmailDomainPart>(actualLength, 4);

            Assert.Equal("EMAIL_DOMAIN.TOO_SHORT_EMAIL_DOMAIN", error.Code);
            Assert.Equal(ErrorType.Validation, error.ErrorType);
            Assert.Equal(
                $"Email domain length '{actualLength}' is below the minimum required "
                + "length of '4' characters. Owner: 'EmailDomainPart'!",
                error.Message
            );
        }

        [Fact]
        public void EmptyPhone_DiagnosticFactory_ReturnsStableCodeCategoryAndOwner()
        {
            var error = PhoneErrors.EmptyPhone<Phone>();

            Assert.Equal("PHONE.EMPTY_PHONE", error.Code);
            Assert.Equal(ErrorType.Validation, error.ErrorType);
            Assert.Equal("Phone number is empty or incomplete. Owner: 'Phone'.", error.Message);
        }
        #endregion

        #region Nullable password constraints
        [Theory]
        [InlineData(null, false, false, false)]
        [InlineData("", false, false, false)]
        [InlineData(" ", false, false, false)]
        [InlineData("1", true, false, false)]
        [InlineData("a", false, true, false)]
        [InlineData("A", false, false, true)]
        [InlineData("aA1", true, true, true)]
        [InlineData("я", false, true, false)]
        [InlineData("Я", false, false, true)]
        [InlineData("\u0661", false, false, false)]
        [InlineData("\uFF11", false, false, false)]
        [InlineData("-", false, false, false)]
        public void PasswordConstraints_NullOrText_UseAsciiDigitsAndUnicodeLetterCase(
            string? value,
            bool digit,
            bool lowercase,
            bool uppercase)
        {
            Assert.Equal(digit, PlainPasswordConstraints.HasDigit(value));
            Assert.Equal(lowercase, PlainPasswordConstraints.HasLowercase(value));
            Assert.Equal(uppercase, PlainPasswordConstraints.HasUppercase(value));
        }
        #endregion

        #region Phone validator entry points
        public static IEnumerable<object[]> MissingPhonePartCases()
        {
            var missingValues = new string?[] { null, "", "\t" };
            foreach (var code in missingValues)
            {
                foreach (var number in missingValues)
                {
                    foreach (var exceptionResult in new[] { false, true })
                    {
                        yield return new object[] { code!, number!, "PHONE.EMPTY_PHONE", "Phone", exceptionResult };
                    }
                }
            }
            foreach (var missing in missingValues)
            {
                foreach (var exceptionResult in new[] { false, true })
                {
                    yield return new object[]
                    {
                        missing!,
                        "981234567",
                        "COUNTRY_CODE.EMPTY_COUNTRY_CODE",
                        "PhoneCountryCode",
                        exceptionResult
                    };
                    yield return new object[]
                    {
                        "+380",
                        missing!,
                        "NATIONAL_NUMBER.EMPTY_NATIONAL_NUMBER",
                        "PhoneNationalNumber",
                        exceptionResult
                    };
                }
            }
        }

        [Theory]
        [MemberData(nameof(MissingPhonePartCases))]
        public void PhoneValidator_MissingParts_ReturnsFirstPresenceFailureWithCorrectContext(
            string? countryCode,
            string? nationalNumber,
            string expectedCode,
            string expectedField,
            bool exceptionResult)
        {
            // Перевіряється внутрішній API валідатора; коректні VO не містять порожніх частин.
            // This checks the internal validator API; valid value objects do not contain empty parts.
            if (exceptionResult)
            {
                var result = PhoneValidator.ValidateForException(OperationType.Restore, countryCode!, nationalNumber!);

                Assert.True(result.IsInvalid);
                var exception = Assert.IsType<DomainDataInconsistencyException>(result.Failure);
                Assert.Equal("DOMAIN.DATA_INCONSISTENCY.EMPTY_VALUE", exception.ExceptionCode.Code);
                Assert.Equal(expectedField, exception.Context["Field"]);
                Assert.Equal("Phone", exception.Context["Type"]);
                Assert.Equal("Restore", exception.Context["Operation"]);

                return;
            }

            var validation = PhoneValidator.ValidateForError(OperationType.Create, countryCode!, nationalNumber!);

            Assert.True(validation.IsInvalid);
            Assert.Equal(expectedCode, validation.Failure.Code);
            Assert.Equal(ErrorType.Validation, validation.Failure.ErrorType);
        }
        #endregion
    }
}
