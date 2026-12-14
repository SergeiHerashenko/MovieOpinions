using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Errors;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones
{
    internal static partial class PhoneValidator
    {
        /// <summary>
        /// Правило створення нового номера: дозволяє лише однозначно мобільні номери за
        /// поточним каталогом.
        ///
        /// (A new-number creation rule that allows only unambiguously mobile numbers
        /// according to the current catalog.)
        /// </summary>
        private sealed class MobileOnlyPhoneRule : IValidationRule<PhoneValidationData, ValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.BusinessRule;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(PhoneValidationData data)
            {
                if (string.IsNullOrWhiteSpace(data.NationalNumber) || string.IsNullOrWhiteSpace(data.CountryCode))
                {
                    throw DomainInvalidOperationException.PreconditionFailed<Phone>(
                        nameof(MobileOnlyPhoneRule),
                        nameof(RequiredRule),
                        data.OperationType,
                        context: new Dictionary<string, object>
                        {
                            ["FieldName"] = nameof(Phone)
                        }
                    );
                }

                var isMobile = PhoneMobilePatternsCatalog.IsUnambiguouslyMobile(data.CountryCode, data.NationalNumber);

                if (isMobile)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                var error = PhoneErrors.MobileNumberRequired<Phone>();

                var failure = new ValidationFailure
                {
                    Error = error,
                    BuildException = operationType =>
                        DomainDataInconsistencyException.InvalidFieldFormat<Phone>(
                            fieldName: nameof(Phone),
                            value: data.CountryCode + data.NationalNumber,
                            operationType: operationType,
                            message: error.Message,
                            context: new Dictionary<string, object>
                            {
                                ["CountryCode"] = data.CountryCode,
                                ["NationalNumberLength"] = data.NationalNumber.Length,
                                ["RequiredNumberType"] = "UnambiguouslyMobile",
                                ["RuleName"] = nameof(MobileOnlyPhoneRule)
                            }
                        )
                };

                return ValidationResult<ValidationFailure>.Invalid(failure);
            }
        }
    }
}
