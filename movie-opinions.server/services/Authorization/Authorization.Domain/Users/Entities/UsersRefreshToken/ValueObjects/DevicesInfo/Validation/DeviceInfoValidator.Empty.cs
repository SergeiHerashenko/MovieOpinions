using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Errors;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Validation
{
    internal static partial class DeviceInfoValidator
    {
        /// <summary>
        /// Перевіряє наявність обов’язкових текстових полів DeviceInfo.
        /// Повертає перше виявлене порушення відповідно до порядку перевірок.
        ///
        /// (Validates the presence of required DeviceInfo text fields.
        /// Returns the first detected violation according to validation order.)
        /// </summary>
        private sealed class RequiredFieldsRule : IValidationRule<DeviceInfoValidationData, ValidationFailure>
        {
            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Presence;

            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(DeviceInfoValidationData data)
            {
                var operatingSystemResult = ValidateOperatingSystem(data.OperatingSystem);

                if (operatingSystemResult.IsInvalid)
                {
                    return operatingSystemResult;
                }

                var browserResult = ValidateBrowser(data.Browser);

                if (browserResult.IsInvalid)
                {
                    return browserResult;
                }

                return ValidateDeviceModel(data.DeviceModel);
            }

            /// <summary>
            /// Перевіряє заповнення операційної системи.
            ///
            /// (Checks that the operating-system value is supplied.)
            /// </summary>
            /// <returns>
            /// Порушення обов’язкового поля або null, якщо значення заповнене.
            ///
            /// (A required-field violation, or null when the value is supplied.)
            /// </returns>
            private static ValidationResult<ValidationFailure> ValidateOperatingSystem(string operatingSystem)
            {
                if (!string.IsNullOrWhiteSpace(operatingSystem))
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.OperatingSystem),
                    DeviceInfoErrors.EmptyOperatingSystem<DeviceInfo>()
                );
            }

            /// <summary>
            /// Перевіряє заповнення браузера.
            ///
            /// (Checks that the browser value is supplied.)
            /// </summary>
            /// <returns>
            /// Порушення обов’язкового поля або null, якщо значення заповнене.
            ///
            /// (A required-field violation, or null when the value is supplied.)
            /// </returns>
            private static ValidationResult<ValidationFailure> ValidateBrowser(string browser)
            {
                if (!string.IsNullOrWhiteSpace(browser))
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.Browser),
                    DeviceInfoErrors.EmptyBrowser<DeviceInfo>()
                );
            }

            /// <summary>
            /// Перевіряє заповнення моделі пристрою.
            ///
            /// (Checks that the device-model value is supplied.)
            /// </summary>
            /// <returns>
            /// Порушення обов’язкового поля або null, якщо значення заповнене.
            ///
            /// (A required-field violation, or null when the value is supplied.)
            /// </returns>
            private static ValidationResult<ValidationFailure> ValidateDeviceModel(string deviceModel)
            {
                if (!string.IsNullOrWhiteSpace(deviceModel))
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.DeviceModel),
                    DeviceInfoErrors.EmptyDeviceModel<DeviceInfo>()
                );
            }

            /// <summary>
            /// Поєднує помилку обов’язкового поля
            /// з фабрикою винятку для відсутнього збереженого значення.
            ///
            /// (Combines a required-field error
            /// with the exception factory for a missing persisted value.)
            /// </summary>
            private static ValidationResult<ValidationFailure> CreateFailure(string fieldName, Error error)
            {
                return ValidationResult<ValidationFailure>.Invalid(
                    new ValidationFailure()
                    {
                        Error = error,
                        BuildException = operationType =>
                            DomainDataInconsistencyException.Empty<DeviceInfo>(
                                fieldName,
                                operationType
                            )
                    }
                );
            }
        }
    }
}
