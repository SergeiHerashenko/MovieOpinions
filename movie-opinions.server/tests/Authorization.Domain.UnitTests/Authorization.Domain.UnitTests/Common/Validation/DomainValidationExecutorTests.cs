
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;
using static Authorization.Domain.UnitTests.Common.Validation.ValidationTestData;

namespace Authorization.Domain.UnitTests.Common.Validation
{
    public class DomainValidationExecutorTests
    {
        [Fact]
        public void ValidateForError_Valid_ReturnsValidWithoutBuildingException()
        {
            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Valid());
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            Assert.True(DomainValidationExecutor.ValidateForError(validator, new Data()).IsValid);
            Assert.Equal(1, rule.CallCount);
        }

        [Fact]
        public void ValidateForError_Invalid_ReturnsOriginalErrorWithoutBuildingException()
        {
            var failure = new ValidationFailure
            {
                Error = Failure().Error,
                BuildException = _ => throw new Exception("Must not build an exception for error validation")
            };

            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Invalid(failure));
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            var result = DomainValidationExecutor.ValidateForError(validator, new Data());

            Assert.True(result.IsInvalid);
            Assert.Same(failure.Error, result.Failure);
        }

        [Fact]
        public void ValidateForException_Valid_ReturnsValid()
        {
            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Valid());
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            Assert.True(DomainValidationExecutor.ValidateForException(validator, new Data()).IsValid);
        }

        [Theory]
        [InlineData(OperationType.Create)]
        [InlineData(OperationType.Update)]
        [InlineData(OperationType.Restore)]
        [InlineData(OperationType.Read)]
        public void ValidateForException_Invalid_BuildsOnceWithOriginalOperation(OperationType operation)
        {
            var expected = new InvalidOperationException("Cause");
            var calls = new List<OperationType>();

            var failure = new ValidationFailure
            {
                Error = Failure().Error,
                BuildException = value => { calls.Add(value); return expected; }
            };

            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Invalid(failure));
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            var result = DomainValidationExecutor.ValidateForException(
                validator, new Data { OperationType = operation });

            Assert.True(result.IsInvalid);
            Assert.Same(expected, result.Failure);
            Assert.Equal(new[] { operation }, calls);
        }

        [Fact]
        public void ValidateForException_FactoryThrows_PropagatesOriginalException()
        {
            var cause = new InvalidOperationException("Cause");

            var failure = new ValidationFailure
            {
                Error = Failure().Error,
                BuildException = _ => throw cause
            };

            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Invalid(failure));
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            Assert.Same(cause, Assert.Throws<InvalidOperationException>(() =>
                DomainValidationExecutor.ValidateForException(validator, new Data())));
        }
    }
}
