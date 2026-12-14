using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.UnitTests.Common.Validation
{
    public class ValidationResultTests
    {
        [Fact]
        public void Valid_HasNoFailure_RejectsFailureAccess()
        {
            var result = ValidationResult<object>.Valid();

            Assert.True(result.IsValid);
            Assert.False(result.IsInvalid);

            var exception = Assert.Throws<DomainInvalidOperationException>(() => result.Failure);

            Assert.Equal("DOMAIN.INVALID_OPERATION.VALUE_ACCESS_ON_FAILURE", exception.ExceptionCode.Code);
        }

        [Fact]
        public void Invalid_NonNullFailure_PreservesExactObject()
        {
            var failure = new object();
            var result = ValidationResult<object>.Invalid(failure);

            Assert.False(result.IsValid);
            Assert.True(result.IsInvalid);
            Assert.Same(failure, result.Failure);
        }

        [Fact]
        public void Invalid_NullFailure_ThrowsDataInconsistency()
        {
            Assert.Throws<DomainDataInconsistencyException>(() => ValidationResult<object>.Invalid(null!));
        }
    }
}
