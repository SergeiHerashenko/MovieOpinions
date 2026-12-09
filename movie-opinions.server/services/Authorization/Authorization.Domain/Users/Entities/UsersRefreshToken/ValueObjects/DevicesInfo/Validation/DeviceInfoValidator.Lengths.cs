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
            private const int MAX_OPERATING_SYSTEM_LENGTH = 100;

            private const int MAX_BROWSER_LENGTH = 100;

            private const int MAX_DEVICE_MODEL_LENGTH = 200;

            /// <inheritdoc/>
            public ValidationPriority Priority => ValidationPriority.Length;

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
            /// Порушення максимальної довжини або null, якщо довжина допустима.
            ///
            /// (A maximum-length violation, or null when the length is allowed.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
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
            /// Порушення максимальної довжини або null, якщо довжина допустима.
            ///
            /// (A maximum-length violation, or null when the length is allowed.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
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
            /// Порушення максимальної довжини або null, якщо довжина допустима.
            ///
            /// (A maximum-length violation, or null when the length is allowed.)
            /// </returns>
            /// <remarks>
            /// Відсутнє значення порушує передумову порядку правил і спричиняє виняток.
            ///
            /// (A missing value violates the rule-ordering precondition and causes an exception.)
            /// </remarks>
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

            /// <summary>
            /// Поєднує помилку довжини поля з фабрикою винятку
            /// та діагностичними значеннями фактичної й максимальної довжини.
            ///
            /// (Combines a field-length error with its exception factory
            /// and diagnostic actual and maximum length values.)
            /// </summary>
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
        }
    }
}
