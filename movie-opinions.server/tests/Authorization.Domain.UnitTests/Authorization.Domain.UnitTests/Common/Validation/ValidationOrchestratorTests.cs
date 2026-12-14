using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Interfaces;
using static Authorization.Domain.UnitTests.Common.Validation.ValidationTestData;

namespace Authorization.Domain.UnitTests.Common.Validation
{
    public class ValidationOrchestratorTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Constructor_InvalidRuleCollection_ThrowsPreconditionException(int kind)
        {
            IReadOnlyCollection<IValidationRule<Data, ValidationFailure>>? rules = kind switch
            {
                0 => null,
                1 => Array.Empty<IValidationRule<Data, ValidationFailure>>(),
                _ => new IValidationRule<Data, ValidationFailure>[] { null! }
            };

            var exception = Assert.Throws<DomainInvalidOperationException>(() =>
                new ValidationOrchestrator<Data, ValidationFailure>(rules!));

            Assert.Equal("DOMAIN.INVALID_OPERATION.PRECONDITION_FAILED", exception.ExceptionCode.Code);
        }

        [Fact]
        public void Validate_AllRulesPass_ReturnsValidAndPassesOriginalData()
        {
            var data = new Data();
            var first = new Rule(1, _ => ValidationResult<ValidationFailure>.Valid());
            var second = new Rule(2, _ => ValidationResult<ValidationFailure>.Valid());
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([first, second]);

            var result = validator.Validate(data);

            Assert.True(result.IsValid);
            Assert.False(result.IsInvalid);
            Assert.Equal(1, first.CallCount);
            Assert.Equal(1, second.CallCount);
            Assert.Same(data, first.LastData);
            Assert.Same(data, second.LastData);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        public void Validate_FirstFailure_StopsRemainingRules(int failingIndex)
        {
            var failure = Failure();

            var rules = Enumerable.Range(0, 3).Select(index => new Rule(index, _ =>
                index == failingIndex
                    ? ValidationResult<ValidationFailure>.Invalid(failure)
                    : ValidationResult<ValidationFailure>.Valid())).ToArray();

            var validator = new ValidationOrchestrator<Data, ValidationFailure>(rules);

            var result = validator.Validate(new Data());

            Assert.True(result.IsInvalid);
            Assert.Same(failure, result.Failure);

            for (var index = 0; index < rules.Length; index++)
            {
                Assert.Equal(index <= failingIndex ? 1 : 0, rules[index].CallCount);
            }
        }

        [Fact]
        public void Constructor_UnsortedPriorities_ExecutesRulesInAscendingOrder()
        {
            var calls = new List<int>();

            var rules = new[] { 30, 10, 20 }.Select(priority => new Rule(priority, _ =>
            {
                calls.Add(priority);
                return ValidationResult<ValidationFailure>.Valid();
            })).ToArray();

            var validator = new ValidationOrchestrator<Data, ValidationFailure>(rules);

            validator.Validate(new Data());

            Assert.Equal(new[] { 10, 20, 30 }, calls);
        }

        [Fact]
        public void Constructor_EqualPriorities_PreservesOriginalOrder()
        {
            var calls = new List<int>();

            var rules = Enumerable.Range(0, 3).Select(index => new Rule(1, _ =>
            {
                calls.Add(index);
                return ValidationResult<ValidationFailure>.Valid();
            })).ToArray();

            var validator = new ValidationOrchestrator<Data, ValidationFailure>(rules);

            validator.Validate(new Data());

            Assert.Equal(new[] { 0, 1, 2 }, calls);
        }

        [Fact]
        public void Constructor_SourceCollectionChanges_DoesNotChangeCapturedRules()
        {
            var rule = new Rule(1, _ => ValidationResult<ValidationFailure>.Valid());
            var source = new List<IValidationRule<Data, ValidationFailure>> { rule };
            var validator = new ValidationOrchestrator<Data, ValidationFailure>(source);
            source.Clear();

            Assert.True(validator.Validate(new Data()).IsValid);
            Assert.Equal(1, rule.CallCount);
        }

        [Fact]
        public void Validate_RuleThrows_PropagatesOriginalException()
        {
            var cause = new InvalidOperationException("Cause");
            var rule = new Rule(1, _ => throw cause);
            var validator = new ValidationOrchestrator<Data, ValidationFailure>([rule]);

            Assert.Same(cause, Assert.Throws<InvalidOperationException>(() => validator.Validate(new Data())));
        }
    }
}
