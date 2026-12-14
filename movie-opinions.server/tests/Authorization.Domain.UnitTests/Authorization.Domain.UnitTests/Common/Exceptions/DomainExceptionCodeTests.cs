using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.DomainException;

namespace Authorization.Domain.UnitTests.Common.Exceptions
{
    public class DomainExceptionCodeTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        [InlineData("\u00a0")]
        public void Constructor_BlankCode_ThrowsDataInconsistency(string? value)
        {
            var exception = Assert.Throws<DomainDataInconsistencyException>(() => new DomainExceptionCode(value!));

            Assert.Equal("code", exception.Context["Field"]);
        }

        [Theory]
        [InlineData("TEST.CODE")]
        [InlineData("lower.code")]
        [InlineData(" CODE ")]
        public void Constructor_NonBlankCode_PreservesWithoutNormalization(string value)
        {
            Assert.Equal(value, new DomainExceptionCode(value).Code);
        }
    }
}
