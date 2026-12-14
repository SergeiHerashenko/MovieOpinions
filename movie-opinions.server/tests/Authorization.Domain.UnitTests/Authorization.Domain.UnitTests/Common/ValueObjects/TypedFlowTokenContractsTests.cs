using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects.ConfirmationFlowTokens;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Domain.UnitTests.Common.ValueObjects
{
    /// <summary>
    /// Перевіряє спільний формат токенів і розділення їхніх доменних типів.
    ///
    /// (Checks the common token format and separation of their domain types.)
    /// </summary>
    public class TypedFlowTokenContractsTests
    {
        private static readonly string Value = Convert.ToBase64String(
            Enumerable.Range(0, 64).Select(index => (byte)index).ToArray());

        private static readonly string[] Kinds = { "Refresh", "Confirmation", "Reset", "Registration" };

        private static ValueObject Restore(string kind, string? value) => kind switch
        {
            "Refresh" => RefreshToken.Restore(value!),

            "Confirmation" => ConfirmationFlowToken.Restore(value!),

            "Reset" => PasswordResetFlowToken.Restore(value!),

            "Registration" => RegistrationFlowToken.Restore(value!),

            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        private static Result Parse(string kind, string? value) => kind switch
        {
            "Refresh" => RefreshToken.Parse(value),

            "Confirmation" => ConfirmationFlowToken.Parse(value),

            "Reset" => PasswordResetFlowToken.Parse(value),

            "Registration" => RegistrationFlowToken.Parse(value),

            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };

        public static IEnumerable<object[]> InvalidCases()
        {
            var inputs = new string?[]
            {
                null, "", " ", "\t\r\n", "abc", new string('!', 88),
                Convert.ToBase64String(new byte[63]), Convert.ToBase64String(new byte[65]),
                " " + Value[1..]
            };

            foreach (var kind in Kinds)
            {
                foreach (var input in inputs)
                {
                    yield return new object[] { kind, input! };
                }
            }
        }

        public static IEnumerable<object[]> EqualityCases()
        {
            foreach (var first in Kinds)
            {
                foreach (var second in Kinds)
                {
                    yield return new object[] { first, second };
                }
            }

        }

        [Theory]
        [MemberData(nameof(InvalidCases))]
        public void RestoreAndParse_InvalidRepresentation_ThrowOrReturnFailureWithoutNormalization(
            string kind,
            string? input)
        {
            Assert.Throws<DomainDataInconsistencyException>(() => Restore(kind, input));

            var result = Parse(kind, input);

            Assert.True(result.IsFailure);
            Assert.Single(result.Errors);
        }

        [Theory]
        [InlineData("Refresh")]
        [InlineData("Confirmation")]
        [InlineData("Reset")]
        [InlineData("Registration")]
        public void RestoreAndParse_ValidRepresentation_PreserveExactToken(string kind)
        {
            var restored = Restore(kind, Value);
            var text = restored is RefreshToken refresh ? refresh.Value : ((FlowToken)restored).Value;

            Assert.Equal(Value, text);
            Assert.Equal(88, text.Length);
            Assert.Equal(64, Convert.FromBase64String(text).Length);
            Assert.True(Parse(kind, Value).IsSuccess);
        }

        [Theory]
        [MemberData(nameof(EqualityCases))]
        public void Equality_SameText_RequiresSameDomainTokenType(string first, string second)
        {
            var left = Restore(first, Value);
            var right = Restore(second, Value);

            Assert.Equal(first == second, left.Equals(right));

            if (first == second)
            {
                Assert.Equal(left.GetHashCode(), right.GetHashCode());
            }
        }
    }
}
