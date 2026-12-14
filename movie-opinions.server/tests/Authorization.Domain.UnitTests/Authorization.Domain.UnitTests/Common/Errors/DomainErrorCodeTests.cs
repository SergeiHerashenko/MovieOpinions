using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using System.Reflection;

namespace Authorization.Domain.UnitTests.Common.Errors
{
    public class DomainErrorCodeTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        [InlineData("\u00a0")]
        public void Constructor_BlankValue_ThrowsDataInconsistency(string? value)
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() => new DomainErrorCode(value!));

            Assert.Equal("value", exception.Context["Field"]);
        }

        [Theory]
        [InlineData("TEST.CODE")]
        [InlineData("lower.code")]
        [InlineData(" CODE ")]
        public void Constructor_NonBlankValue_PreservesWithoutNormalization(string value)
        {
            Assert.Equal(value, new DomainErrorCode(value).Value);
        }

        [Fact]
        public void ErrorCodeCatalog_PublicCodes_AreNonBlankAndUnique()
        {
            var codes = typeof(DomainErrorCodes).GetNestedTypes(BindingFlags.Public)
                .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
                .Where(field => field.FieldType == typeof(DomainErrorCode))
                .Select(field => Assert.IsType<DomainErrorCode>(field.GetValue(null)).Value)
                .ToArray();

            Assert.NotEmpty(codes);
            Assert.All(codes, code => Assert.False(string.IsNullOrWhiteSpace(code)));
            Assert.Equal(codes.Length, codes.Distinct(StringComparer.Ordinal).Count());
        }
    }
}
