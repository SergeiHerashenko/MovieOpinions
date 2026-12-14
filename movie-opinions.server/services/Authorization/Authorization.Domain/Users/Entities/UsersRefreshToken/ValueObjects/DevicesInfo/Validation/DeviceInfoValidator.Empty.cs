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

            #region Validation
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
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <param name="operatingSystem">
            /// Назва операційної системи.
            ///
            /// (The operating system name.)
            /// </param>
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
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <param name="browser">
            /// Назва браузера.
            ///
            /// (The browser name.)
            /// </param>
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
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <param name="deviceModel">
            /// Модель пристрою.
            ///
            /// (The device model.)
            /// </param>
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
            #endregion

            #region Failure Construction
            /// <summary>
            /// Поєднує помилку обов’язкового поля
            /// з фабрикою винятку для відсутнього збереженого значення.
            ///
            /// (Combines a required-field error
            /// with the exception factory for a missing persisted value.)
            /// </summary>
            /// <param name="fieldName">
            /// Назва поля, значення або колбека для діагностики.
            ///
            /// (The field, value, or callback name used in diagnostics.)
            /// </param>
            /// <param name="error">
            /// Очікувана помилка порушеного правила.
            ///
            /// (The expected error describing the violated rule.)
            /// </param>
            /// <returns>
            /// Опис порушення з очікуваною помилкою та фабрикою доменного винятку.
            ///
            /// (The failure description containing the expected error and domain exception
            /// factory.)
            /// </returns>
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
            #endregion
        }
    }
}
