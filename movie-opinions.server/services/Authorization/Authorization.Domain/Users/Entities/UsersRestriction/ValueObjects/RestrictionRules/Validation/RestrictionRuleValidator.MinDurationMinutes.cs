using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Errors;

namespace Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Validation
{
    internal static partial class RestrictionRuleValidator
    {
        /// <summary>
        /// Перевіряє, що тривалість обмеження є додатною кількістю хвилин.
        ///
        /// (Validates that the restriction duration is a positive number of minutes.)
        /// </summary>
        private sealed class MinDurationMinutesRule : IValidationRule<RestrictionRuleValidationData, ValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Format;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(RestrictionRuleValidationData data)
            {
                if (data.DurationMinutes > 0)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                var failure = new ValidationFailure()
                {
                    Error = RestrictionRuleErrors.InvalidDuration<RestrictionRule>(data.DurationMinutes),
                    BuildException = operationType =>
                        DomainDataInconsistencyException.ValueOutOfRange<RestrictionRule>(
                            nameof(RestrictionRule.DurationMinutes),
                            data.DurationMinutes,
                            operationType
                        )
                };

                return ValidationResult<ValidationFailure>.Invalid(failure);
            }
        }
    }
}
