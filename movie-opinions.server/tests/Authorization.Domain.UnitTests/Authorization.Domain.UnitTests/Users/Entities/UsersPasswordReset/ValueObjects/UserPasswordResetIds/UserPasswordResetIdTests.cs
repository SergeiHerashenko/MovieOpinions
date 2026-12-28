using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds.Errors;

namespace Authorization.Domain.UnitTests.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds
{
    public class UserPasswordResetIdTests
    {
        #region Create
        [Fact]
        public void Create_ReturnsNonEmptyVersion7Guid()
        {
            var id = UserPasswordResetId.Create();

            Assert.NotEqual(Guid.Empty, id.Value);
            Assert.Equal(7, id.Value.Version);
        }

        [Fact]
        public void Create_SeparateCalls_ReturnDifferentValues()
        {
            var first = UserPasswordResetId.Create();
            var second = UserPasswordResetId.Create();

            Assert.NotEqual(first.Value, second.Value);
        }
        #endregion

        #region Restore
        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000001")]
        [InlineData("11111111-1111-4111-8111-111111111111")]
        [InlineData("0197f1a0-1234-7abc-8def-0123456789ab")]
        [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
        public void Restore_NonEmptyGuid_PreservesValue(string guidText)
        {
            var value = Guid.Parse(guidText);

            var id = UserPasswordResetId.Restore(value);

            Assert.Equal(value, id.Value);
        }

        [Fact]
        public void Restore_EmptyGuid_ThrowsDomainDataInconsistencyException()
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(
                () => UserPasswordResetId.Restore(Guid.Empty)
            );
            Assert.Equal("DOMAIN.DATA_INCONSISTENCY.EMPTY_VALUE", exception.ExceptionCode.Code);
            Assert.Equal(ExceptionType.DataInconsistency, exception.ExceptionType);
            Assert.Equal("Domain", exception.Context["Layer"]);
            Assert.Equal("UserPasswordResetId", exception.Context["Type"]);
            Assert.Equal("value", exception.Context["Field"]);
            Assert.Equal("Restore", exception.Context["Operation"]);
        }
        #endregion

        #region Parse
        [Theory]
        [InlineData("00000000-0000-0000-0000-000000000001")]
        [InlineData("11111111-1111-4111-8111-111111111111")]
        [InlineData("0197f1a0-1234-7abc-8def-0123456789ab")]
        [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
        public void Parse_NonEmptyGuid_PreservesValueAndMatchesRestoredId(string guidText)
        {
            var value = Guid.Parse(guidText);

            var result = UserPasswordResetId.Parse(value);

            Assert.True(result.IsSuccess);
            Assert.False(result.IsFailure);
            Assert.Empty(result.Errors);

            var parsed = result.Value;
            var restored = UserPasswordResetId.Restore(value);

            Assert.Equal(value, parsed.Value);
            Assert.NotSame(restored, parsed);
            Assert.True(parsed.Equals((object)restored));
            Assert.True(restored.Equals((object)parsed));
            Assert.Equal(restored.GetHashCode(), parsed.GetHashCode());

            Guid converted = parsed;
            Assert.Equal(value, converted);
        }

        [Fact]
        public void CreateThenParse_PreservesValueEqualityAndHashCode()
        {
            var created = UserPasswordResetId.Create();

            var result = UserPasswordResetId.Parse(created.Value);

            Assert.True(result.IsSuccess);
            Assert.False(result.IsFailure);
            Assert.Empty(result.Errors);

            var parsed = result.Value;

            Assert.Equal(created.Value, parsed.Value);
            Assert.NotSame(created, parsed);
            Assert.True(created.Equals((object)parsed));
            Assert.True(parsed.Equals((object)created));
            Assert.Equal(created.GetHashCode(), parsed.GetHashCode());
        }

        [Fact]
        public void Parse_EmptyGuid_ReturnsEmptyFailure()
        {
            var result = UserPasswordResetId.Parse(Guid.Empty);

            Assert.True(result.IsFailure);
            Assert.False(result.IsSuccess);

            var error = Assert.Single(result.Errors);

            Assert.Equal("USER_PASSWORD_RESET_ID.EMPTY", error.Code);
            Assert.Equal(DomainErrorCodes.UserPasswordResetId.Empty.Value, error.Code);
            Assert.Equal(ErrorType.Validation, error.ErrorType);
            Assert.Equal(
                "Password reset identifier validation failed for type 'UserPasswordResetId': the value is empty.",
                error.Message
            );
        }
        #endregion

        #region Error factory
        [Fact]
        public void Empty_ErrorFactory_PreservesCodeCategoryAndOwner()
        {
            var error = UserPasswordResetIdErrors.Empty<UserPasswordResetIdTests>();

            Assert.Equal("USER_PASSWORD_RESET_ID.EMPTY", error.Code);
            Assert.Equal(DomainErrorCodes.UserPasswordResetId.Empty.Value, error.Code);
            Assert.Equal(ErrorType.Validation, error.ErrorType);
            Assert.Equal(
                "Password reset identifier validation failed for type 'UserPasswordResetIdTests': " +
                "the value is empty.",
                error.Message
            );
        }
        #endregion

        #region Implicit conversion
        [Fact]
        public void ImplicitConversion_ValidId_ReturnsUnderlyingGuid()
        {
            var value = Guid.Parse("11111111-1111-4111-8111-111111111111");
            var id = UserPasswordResetId.Restore(value);

            Guid actual = id;

            Assert.Equal(value, actual);
        }
        #endregion

        #region Equality
        [Fact]
        public void GetEqualityComponents_ValidId_ReturnsSingleGuidComponent()
        {
            var value = Guid.Parse("11111111-1111-4111-8111-111111111111");
            var id = UserPasswordResetId.Restore(value);

            var component = Assert.Single(id.GetEqualityComponents());
            Assert.Equal(value, component);
            Assert.IsType<Guid>(component);
        }

        [Fact]
        public void CreateThenRestore_PreservesValueEqualityAndHashCode()
        {
            var created = UserPasswordResetId.Create();
            var restored = UserPasswordResetId.Restore(created.Value);

            Assert.Equal(created.Value, restored.Value);
            Assert.NotSame(created, restored);
            Assert.True(created.Equals((object)restored));
            Assert.True(restored.Equals((object)created));
            Assert.Equal(created.GetHashCode(), restored.GetHashCode());
        }

        [Fact]
        public void Equals_DifferentValues_ReturnsFalse()
        {
            var first = UserPasswordResetId.Restore(Guid.Parse("11111111-1111-4111-8111-111111111111"));
            var second = UserPasswordResetId.Restore(Guid.Parse("22222222-2222-4222-8222-222222222222"));

            Assert.False(first.Equals((object)second));
            Assert.False(second.Equals((object)first));
        }
        #endregion
    }
}
