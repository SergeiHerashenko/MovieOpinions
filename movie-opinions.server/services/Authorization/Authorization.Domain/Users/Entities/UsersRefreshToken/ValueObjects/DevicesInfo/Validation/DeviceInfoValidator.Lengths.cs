using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Common.Validation.Enums;
using Authorization.Domain.Common.Validation.Interfaces;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Errors;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Validation
{
    internal static partial class DeviceInfoValidator
    {
        /// <summary>
        /// Перевіряє, що довжина обов’язкових текстових полів DeviceInfo
        /// не перевищує встановлені обмеження.
        ///
        /// Правило повинно виконуватися лише після успішної перевірки
        /// наявності всіх текстових значень правилом
        /// <see cref="RequiredFieldsRule"/>.
        ///
        /// (Validates that required DeviceInfo text fields
        /// do not exceed their configured length limits.
        ///
        /// The rule must only execute after the presence of all text values
        /// has been successfully validated by
        /// <see cref="RequiredFieldsRule"/>.)
        /// </summary>
        private sealed class FieldLengthsRule : IValidationRule<DeviceInfoValidationData, ValidationFailure>
        {
            /// <summary>
            /// Максимальна довжина назви операційної системи: 100 символів.
            ///
            /// (The maximum operating system name length: 100 characters.)
            /// </summary>
            private const int MAX_OPERATING_SYSTEM_LENGTH = 100;

            /// <summary>
            /// Максимальна довжина назви браузера: 100 символів.
            ///
            /// (The maximum browser name length: 100 characters.)
            /// </summary>
            private const int MAX_BROWSER_LENGTH = 100;

            /// <summary>
            /// Максимальна довжина моделі пристрою: 200 символів.
            ///
            /// (The maximum device model length: 200 characters.)
            /// </summary>
            private const int MAX_DEVICE_MODEL_LENGTH = 200;

            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Length;

            #region Validation
            /// <inheritdoc/>
            public ValidationResult<ValidationFailure> Validate(DeviceInfoValidationData data)
            {
                var operatingSystemResult = ValidateOperatingSystemLength(data.OperationType, data.OperatingSystem);

                if (operatingSystemResult.IsInvalid)
                {
                    return operatingSystemResult;
                }

                var browserResult = ValidateBrowserLength(data.OperationType, data.Browser);

                if (browserResult.IsInvalid)
                {
                    return browserResult;
                }

                return ValidateDeviceModelLength(data.OperationType, data.DeviceModel);
            }

            /// <summary>
            /// Перевіряє максимальну довжину операційної системи
            /// після перевірки обов’язкового заповнення.
            ///
            /// (Checks the maximum length of the operating-system value
            /// after required-field validation.)
            /// </summary>
            /// <returns>
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
            /// <param name="operationType">
            /// Тип доменної операції для діагностики.
            ///
            /// (The domain operation type used in diagnostics.)
            /// </param>
            /// <param name="operatingSystem">
            /// Назва операційної системи.
            ///
            /// (The operating system name.)
            /// </param>
            private static ValidationResult<ValidationFailure> ValidateOperatingSystemLength(
                OperationType operationType,
                string operatingSystem)
            {
                if (string.IsNullOrWhiteSpace(operatingSystem))
                {
                    throw CreatePreconditionException(
                        nameof(DeviceInfo.OperatingSystem),
                        operationType
                    );
                }

                if (operatingSystem.Length <= MAX_OPERATING_SYSTEM_LENGTH)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.OperatingSystem),
                    operatingSystem.Length,
                    MAX_OPERATING_SYSTEM_LENGTH,
                    DeviceInfoErrors.TooLongOperatingSystem<DeviceInfo>(
                        operatingSystem.Length,
                        MAX_OPERATING_SYSTEM_LENGTH
                    )
                );
            }

            /// <summary>
            /// Перевіряє максимальну довжину браузера
            /// після перевірки обов’язкового заповнення.
            ///
            /// (Checks the maximum length of the browser value
            /// after required-field validation.)
            /// </summary>
            /// <returns>
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
            /// <param name="operationType">
            /// Тип доменної операції для діагностики.
            ///
            /// (The domain operation type used in diagnostics.)
            /// </param>
            /// <param name="browser">
            /// Назва браузера.
            ///
            /// (The browser name.)
            /// </param>
            private static ValidationResult<ValidationFailure> ValidateBrowserLength(
                OperationType operationType,
                string browser)
            {
                if (string.IsNullOrWhiteSpace(browser))
                {
                    throw CreatePreconditionException(
                        nameof(DeviceInfo.Browser),
                        operationType
                    );
                }

                if (browser.Length <= MAX_BROWSER_LENGTH)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.Browser),
                    browser.Length,
                    MAX_BROWSER_LENGTH,
                    DeviceInfoErrors.TooLongBrowser<DeviceInfo>(
                        browser.Length,
                        MAX_BROWSER_LENGTH
                    )
                );
            }

            /// <summary>
            /// Перевіряє максимальну довжину моделі пристрою
            /// після перевірки обов’язкового заповнення.
            ///
            /// (Checks the maximum length of the device-model value
            /// after required-field validation.)
            /// </summary>
            /// <returns>
            /// Успішний ValidationResult, якщо правило виконане; інакше невдалий
            /// ValidationResult з описом порушення.
            ///
            /// (A valid ValidationResult when the rule is satisfied; otherwise an invalid
            /// ValidationResult containing the failure description.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
            /// <param name="operationType">
            /// Тип доменної операції для діагностики.
            ///
            /// (The domain operation type used in diagnostics.)
            /// </param>
            /// <param name="deviceModel">
            /// Модель пристрою.
            ///
            /// (The device model.)
            /// </param>
            private static ValidationResult<ValidationFailure> ValidateDeviceModelLength(
                OperationType operationType,
                string deviceModel)
            {
                if (string.IsNullOrWhiteSpace(deviceModel))
                {
                    throw CreatePreconditionException(
                        nameof(DeviceInfo.DeviceModel),
                        operationType
                    );
                }

                if (deviceModel.Length <= MAX_DEVICE_MODEL_LENGTH)
                {
                    return ValidationResult<ValidationFailure>.Valid();
                }

                return CreateFailure(
                    nameof(DeviceInfo.DeviceModel),
                    deviceModel.Length,
                    MAX_DEVICE_MODEL_LENGTH,
                    DeviceInfoErrors.TooLongDeviceModel<DeviceInfo>(
                        deviceModel.Length,
                        MAX_DEVICE_MODEL_LENGTH
                    )
                );
            }
            #endregion

            #region Failure Construction
            /// <summary>
            /// Поєднує помилку довжини поля з фабрикою винятку
            /// та діагностичними значеннями фактичної й максимальної довжини.
            ///
            /// (Combines a field-length error with its exception factory
            /// and diagnostic actual and maximum length values.)
            /// </summary>
            /// <param name="fieldName">
            /// Назва поля, значення або колбека для діагностики.
            ///
            /// (The field, value, or callback name used in diagnostics.)
            /// </param>
            /// <param name="actualLength">
            /// Фактична довжина значення, для якого створюється помилка.
            ///
            /// (The actual length of the value described by the error.)
            /// </param>
            /// <param name="maximumLength">
            /// Максимально дозволена довжина.
            ///
            /// (The maximum allowed length.)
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
            private static ValidationResult<ValidationFailure> CreateFailure(
                string fieldName,
                int actualLength,
                int maximumLength,
                Error error)
            {
                return ValidationResult<ValidationFailure>.Invalid(
                    new ValidationFailure()
                    {
                        Error = error,
                        BuildException = operationType => DomainDataInconsistencyException.ValueOutOfRange<DeviceInfo>(
                            fieldName,
                            actualLength,
                            operationType,
                            context: new Dictionary<string, object>
                            {
                                ["ActualLength"] = actualLength,
                                ["MaximumLength"] = maximumLength
                            }
                        )
                    }
                );
            }

            /// <summary>
            /// Створює виняток про порушення передумови:
            /// обов’язкове поле має бути перевірене перед перевіркою довжини.
            ///
            /// (Creates a precondition exception:
            /// a required field must be validated before its length is checked.)
            /// </summary>
            /// <param name="fieldName">
            /// Назва поля, значення або колбека для діагностики.
            ///
            /// (The field, value, or callback name used in diagnostics.)
            /// </param>
            /// <param name="operationType">
            /// Тип доменної операції для діагностики.
            ///
            /// (The domain operation type used in diagnostics.)
            /// </param>
            /// <returns>
            /// Об’єкт винятку порушеної передумови; метод сам його не кидає.
            ///
            /// (The precondition exception object; the method does not throw it itself.)
            /// </returns>
            private static DomainInvalidOperationException CreatePreconditionException(
                string fieldName,
                OperationType operationType)
            {
                return DomainInvalidOperationException.PreconditionFailed<DeviceInfo>(
                    nameof(FieldLengthsRule),
                    nameof(RequiredFieldsRule),
                    operationType,
                    context: new Dictionary<string, object>
                    {
                        ["FieldName"] = fieldName
                    }
                );
            }
            #endregion
        }
    }
}
