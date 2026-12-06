using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.PasswordUser.Errors;

namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword
{
    internal static partial class PlainPasswordValidator
    {
        /// <summary>
        /// Перевіряє, що довжина пароля відповідає
        /// встановленому мінімальному значенню.
        ///
        /// Правило повинно виконуватися лише після успішного
        /// виконання <see cref="RequiredRule"/>.
        ///
        /// (Validates that the password length satisfies
        /// the configured minimum.
        ///
        /// The rule must execute only after
        /// <see cref="RequiredRule"/> succeeds.)
        /// </summary>
        private sealed class TooShortPlainPasswordRule
            : IValidationRule<PlainPasswordValidationData, ErrorValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Length;

            /// <inheritdoc/>
            public ValidationResult<ErrorValidationFailure> Validate(PlainPasswordValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.Value))
                {
                    throw CreatePreconditionException(
                        nameof(TooShortPlainPasswordRule),
                        data.OperationType
                    );
                }

                if (data.Value.Length >= PlainPasswordConstraints.MIN_LENGTH_PLAIN_PASSWORD)
                {
                    return ValidationResult<ErrorValidationFailure>.Valid();
                }

                var feilure = new ErrorValidationFailure()
                {
                    Error = PlainPasswordErrors.TooShortPlainPassword<PlainPassword>(
                        data.Value.Length,
                        PlainPasswordConstraints.MIN_LENGTH_PLAIN_PASSWORD
                    )
                };

                return ValidationResult<ErrorValidationFailure>.Invalid(feilure);
            }
        }
    }
}
