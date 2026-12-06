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
        /// Перевіряє, що значення починається із символу '+',
        /// а решта символів є ASCII-цифрами.
        /// Перша цифра після '+', якщо вона присутня, не може бути нулем.
        ///
        /// Наявність цифр та допустима довжина перевіряються
        /// окремими правилами довжини.
        ///
        /// Правило вимагає успішного виконання
        /// <see cref="RequiredRule"/>.
        ///
        /// (Validates that the value begins with '+'
        /// and all remaining characters are ASCII digits.
        /// The first digit after '+', when present, must not be zero.
        ///
        /// The presence of digits and the permitted length are checked
        /// by separate length rules.
        ///
        /// This rule requires successful validation by
        /// <see cref="RequiredRule"/>.)
        /// </summary>
        private sealed class FormatCountryCodeRule : IValidationRule<CountryCodeValidationData, ValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Format;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(CountryCodeValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.Value))
                {
                    throw DomainInvalidOperationException.PreconditionFailed<PhoneCountryCode>(
                        nameof(FormatCountryCodeRule),
                        nameof(RequiredRule),
                        data.OperationType,
                        context: new Dictionary<string, object>
                        {
                            ["FieldName"] = nameof(PhoneCountryCode.Value)
                        }
                    );
                }

                if (HasValidFormat(data.Value))
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(data.Value);
            }

            /// <summary>
            /// Перевіряє початковий символ '+', допустимість ASCII-цифр
            /// після нього та відсутність початкового нуля у цифровій частині.
            ///
            /// Наявність цифр і допустима довжина перевіряються
            /// окремими правилами довжини.
            ///
            /// (Checks the leading '+' character, permits only ASCII digits
            /// after it, and rejects a leading zero in the digit portion.
            ///
            /// The presence of digits and the permitted length are checked
            /// by separate length rules.)
            /// </summary>
            /// <param name="value">
            /// Значення, що перевіряється.
            ///
            /// (The value to validate.)
            /// </param>
            /// <returns>
            /// true, якщо значення відповідає вимогам правила формату
            /// без урахування довжини; інакше false.
            ///
            /// (true if the value satisfies the format rule
            /// regardless of length; otherwise, false.)
            /// </returns>
            private static bool HasValidFormat(string value)
            {
                if (!value.StartsWith('+'))
                {
                    return false;
                }

                var digits = value[1..];

                if (!digits.All(char.IsAsciiDigit))
                {
                    return false;
                }

                if (digits.Length > 0 && digits[0] == '0')
                {
                    return false;
                }

                return true;
            }

            /// <summary>
            /// Створює невдалий результат валідації для порушення
            /// правила формату міжнародного телефонного коду.
            ///
            /// (Creates a failed validation result for a violation
            /// of the international telephone country-code format rule.)
            /// </summary>
            /// <param name="value">
            /// Некоректне значення телефонного коду.
            ///
            /// (The invalid country calling code.)
            /// </param>
            /// <returns>
            /// Невдалий результат з описом порушення, що містить
            /// доменну помилку та фабрику відповідного винятку.
            ///
            /// (A failed result containing a violation description
            /// with a domain error and the corresponding exception factory.)
            /// </returns>
            private static ValidationResult<ValidationFailure> CreateFailure(string value)
            {
                var failure = new ValidationFailure()
                {
                    Error = CountryCodeErrors.InvalidFormatCountryCode<PhoneCountryCode>(),
                    BuildException = operationType =>
                        DomainDataInconsistencyException.InvalidFieldFormat<PhoneCountryCode>(
                            nameof(PhoneCountryCode.Value),
                            value,
                            operationType
                        )
                };

                return ValidationResult<ValidationFailure>.Invalid(failure);
            }
        }
    }
}
