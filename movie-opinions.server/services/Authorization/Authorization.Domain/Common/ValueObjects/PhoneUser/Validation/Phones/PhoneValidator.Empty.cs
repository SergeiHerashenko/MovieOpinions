using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Errors;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones
{
    internal static partial class PhoneValidator
    {
        /// <summary>
        /// Перевіряє наявність міжнародного коду країни
        /// та національної частини телефонного номера.
        ///
        /// Виконується на початку структурної валідації
        /// та встановлює передумову для перевірки каталогу
        /// й подальших політик створення.
        ///
        /// (Validates the presence of the international country code
        /// and national part of a telephone number.
        ///
        /// Executes at the beginning of structural validation
        /// and establishes the prerequisite for the catalog check
        /// and subsequent creation policies.)
        /// </summary>
        private sealed class RequiredRule : IValidationRule<PhoneValidationData, ValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Presence;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(PhoneValidationData data)
            {
                var isCountryCodeEmpty = string.IsNullOrWhiteSpace(data.CountryCode);
                var isNationalNumberEmpty = string.IsNullOrWhiteSpace(data.NationalNumber);

                return (isCountryCodeEmpty, isNationalNumberEmpty) switch
                {
                    (true, true) => ValidationResult<ValidationFailure>.Invalid(
                        new ValidationFailure()
                        {
                            Error = PhoneErrors.EmptyPhone<Phone>(),
                            BuildException = operationType =>
                                DomainDataInconsistencyException.Empty<Phone>(
                                    nameof(Phone),
                                    operationType
                                )
                        }
                    ),

                    (true, false) => ValidationResult<ValidationFailure>.Invalid(
                        new ValidationFailure()
                        {
                            Error = CountryCodeErrors.EmptyCountryCode<Phone>(),
                            BuildException = operationType =>
                                DomainDataInconsistencyException.Empty<Phone>(
                                    nameof(Phone.PhoneCountryCode),
                                    operationType
                                )
                        }
                    ),

                    (false, true) => ValidationResult<ValidationFailure>.Invalid(
                        new ValidationFailure()
                        {
                            Error = NationalNumberErrors.EmptyNationalNumber<Phone>(),
                            BuildException = operationType =>
                                DomainDataInconsistencyException.Empty<Phone>(
                                    nameof(Phone.PhoneNationalNumber),
                                    operationType
                                )
                        }
                    ),

                    (false, false) => ValidationResult<ValidationFailure>.Valid()
                };
            }
        }
    }
}
