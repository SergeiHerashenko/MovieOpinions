using Authorization.Domain.Common.ValueObjects.PasswordUser;

namespace Authorization.Domain.UnitTests.Common.ValueObjects.PasswordUser
{
    public class PlainPasswordParsingTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Parse_BlankValue_ReturnsExpectedFailure(string? value)
        {
            var result = PlainPassword.Parse(value);

            Assert.True(result.IsFailure);
            Assert.Single(result.Errors);
        }

        [Theory]
        [InlineData("x")]
        [InlineData("123")]
        [InlineData("безцифр")]
        [InlineData("  password  ")]
        [InlineData("OldPassword1")]
        public void Parse_NonBlankValue_PreservesLegacyPasswordWithoutApplyingCreationPolicy(string value)
        {
            var result = PlainPassword.Parse(value);

            Assert.True(result.IsSuccess);
            Assert.Equal(value, result.Value.Value);
        }
    }
}
