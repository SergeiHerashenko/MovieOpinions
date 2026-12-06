using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Errors;

namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword
{
    internal static partial class PlainPasswordValidator
    {
        /// <summary>
        /// Перевіряє наявність щонайменше однієї малої літери.
        ///
        /// Правило повинно виконуватися лише після успішного
        /// виконання <see cref="RequiredRule"/>.
        ///
        /// (Validates the presence of at least one lowercase letter.
        ///
        /// The rule must execute only after
        /// <see cref="RequiredRule"/> succeeds.)
        /// </summary>
        private sealed class LowercaseLetterRequiredRule
            : IValidationRule<PlainPasswordValidationData, ErrorValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Format;

            /// <inheritdoc/>
            public ValidationResult<ErrorValidationFailure> Validate(PlainPasswordValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.Value))
                {
                    throw CreatePreconditionException(
                        nameof(LowercaseLetterRequiredRule),
                        data.OperationType
                    );
                }

                if (PlainPasswordConstraints.HasLowercase(data.Value))
                {
                    return ValidationResult<ErrorValidationFailure>.Valid();
                }

                var failure = new ErrorValidationFailure()
                {
                    Error = PlainPasswordErrors.MissingLowercaseLetterPlainPassword<PlainPassword>()
                };

                return ValidationResult<ErrorValidationFailure>.Invalid(failure);
            }
        }
    }
}
