using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Errors;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.CountryCode
{
    internal static partial class CountryCodeValidator
    {
        /// <summary>
        /// Перевіряє, що загальна довжина міжнародного телефонного коду,
        /// включно із символом '+', не перевищує чотирьох символів.
        ///
        /// Правило вимагає успішного виконання
        /// <see cref="RequiredRule"/>.
        ///
        /// (Validates that the complete international telephone country code,
        /// including the '+' character, does not exceed four characters.
        ///
        /// This rule requires successful validation by
        /// <see cref="RequiredRule"/>.)
        /// </summary>
        private sealed class TooLongCountryCodeRule : IValidationRule<CountryCodeValidationData, ValidationFailure>
        {
            /// <summary>
            /// Максимальна довжина міжнародного коду разом із символом +: 4 символи.
            ///
            /// (The maximum calling-code length including the + sign: 4 characters.)
            /// </summary>
            private const int MAX_LENGTH_PHONE_COUNTRY_CODE = 4;

            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Length;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(CountryCodeValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.Value))
                {
                    throw DomainInvalidOperationException.PreconditionFailed<PhoneCountryCode>(
                        nameof(TooLongCountryCodeRule),
                        nameof(RequiredRule),
                        data.OperationType,
                        context: new Dictionary<string, object>
                        {
                            ["FieldName"] = nameof(PhoneCountryCode.Value)
                        }
                    );
                }

                if (data.Value.Length <= MAX_LENGTH_PHONE_COUNTRY_CODE)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                var failure = new ValidationFailure()
                {
                    Error = CountryCodeErrors.TooLongCountryCode<PhoneCountryCode>(
                        data.Value.Length,
                        MAX_LENGTH_PHONE_COUNTRY_CODE
                    ),
                    BuildException = operationType =>
                        DomainDataInconsistencyException.ValueOutOfRange<PhoneCountryCode>(
                            nameof(PhoneCountryCode.Value),
                            data.Value.Length,
                            operationType,
                            context: new Dictionary<string, object>
                            {
                                ["ActualLength"] = data.Value.Length,
                                ["MaximumLength"] = MAX_LENGTH_PHONE_COUNTRY_CODE
                            }
                        )
                };

                return ValidationResult<ValidationFailure>.Invalid(failure);
            }
        }
    }
}
