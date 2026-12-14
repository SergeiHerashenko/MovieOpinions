using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;

namespace Authorization.Domain.UnitTests.Common.Validation
{
    /// <summary>
    /// Керовані правила відокремлюють перевірку оркестратора від конкретних VO.
    ///
    /// (Controlled rules isolate orchestrator checks from individual value objects.)
    /// </summary>
    internal static class ValidationTestData
    {
        internal sealed class Data : IValidationData, IHasOperationType
        {
            public OperationType OperationType { get; init; } = OperationType.Create;
        }

        internal sealed class Rule : IValidationRule<Data, ValidationFailure>
        {
            private readonly Func<Data, ValidationResult<ValidationFailure>> _validate;
            public ValidationPriority Priority { get; }
            public int CallCount { get; private set; }
            public Data? LastData { get; private set; }

            public Rule(int priority, Func<Data, ValidationResult<ValidationFailure>> validate)
            {
                Priority = (ValidationPriority)priority;
                _validate = validate;
            }

            public ValidationResult<ValidationFailure> Validate(Data data)
            {
                CallCount++;
                LastData = data;
                return _validate(data);
            }
        }

        internal static ValidationFailure Failure(string code = "TEST.FAILURE") => new()
        {
            Error = new Error(new DomainErrorCode(code), "Validation failure", ErrorType.Validation),
            BuildException = operation => new InvalidOperationException(operation.ToString())
        };
    }
}
