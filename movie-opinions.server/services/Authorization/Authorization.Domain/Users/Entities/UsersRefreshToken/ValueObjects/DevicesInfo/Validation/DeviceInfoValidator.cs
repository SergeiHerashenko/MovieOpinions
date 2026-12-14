using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;
using Authorization.Domain.Users.Entities.UsersRefreshToken.Enums;

namespace Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo.Validation
{
    /// <summary>
    /// Координує повний набір правил валідації DeviceInfo
    /// та формує потрібне представлення виявленої помилки.
    ///
    /// (Coordinates the complete DeviceInfo validation rule set
    /// and produces the required representation of a detected failure.)
    /// </summary>
    internal static partial class DeviceInfoValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил перевірки обов’язкових
        /// текстових полів, типу пристрою та довжини значень.
        ///
        /// (Contains the ordered rule set for validating required
        /// text fields, the device type, and value lengths.)
        /// </summary>
        private static readonly ValidationOrchestrator<DeviceInfoValidationData, ValidationFailure> _validation = new(
            [
                new RequiredFieldsRule(),
                new ValidDeviceTypeRule(),
                new FieldLengthsRule()
            ]
        );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє дані та повертає ValidationResult з очікуваною помилкою першого
        /// порушеного правила або без порушення.
        ///
        /// (Validates the data and returns a ValidationResult with the expected error of
        /// the first violated rule, or with no failure.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="deviceType">
        /// Визначений тип пристрою.
        ///
        /// (The detected device type.)
        /// </param>
        /// <param name="operatingSystem">
        /// Назва операційної системи.
        ///
        /// (The name of the operating system.)
        /// </param>
        /// <param name="browser">
        /// Назва браузера.
        ///
        /// (The browser name.)
        /// </param>
        /// <param name="deviceModel">
        /// Назва або модель пристрою.
        ///
        /// (The device name or model.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult із
        /// першою доменною помилкою.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the first domain error.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил валідації.
        ///
        /// (Thrown when an internal precondition or the required
        /// execution order of validation rules is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(
            OperationType operationType,
            DeviceType deviceType,
            string operatingSystem,
            string browser,
            string deviceModel)
        {
            var data = BuildData(operationType, deviceType, operatingSystem, browser, deviceModel);

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }

        /// <summary>
        /// Перевіряє дані та повертає результат валідації; за порушення створює об’єкт
        /// винятку, але самостійно його не кидає. Прямі винятки правил не перехоплюються.
        ///
        /// (Validates the data and returns a validation result; on failure, constructs an
        /// exception object without throwing it. Exceptions thrown directly by rules are
        /// not caught.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="deviceType">
        /// Відновлений тип пристрою.
        ///
        /// (The persisted device type.)
        /// </param>
        /// <param name="operatingSystem">
        /// Відновлена назва операційної системи.
        ///
        /// (The persisted operating system name.)
        /// </param>
        /// <param name="browser">
        /// Відновлена назва браузера.
        ///
        /// (The persisted browser name.)
        /// </param>
        /// <param name="deviceModel">
        /// Відновлена назва або модель пристрою.
        ///
        /// (The persisted device name or model.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult зі
        /// створеним об’єктом винятку; результат не є null.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the constructed exception object; the result is never null.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил валідації.
        ///
        /// (Thrown when an internal precondition or the required
        /// execution order of validation rules is violated.)
        /// </exception>
        internal static ValidationResult<Exception> ValidateForException(
            OperationType operationType,
            DeviceType deviceType,
            string operatingSystem,
            string browser,
            string deviceModel)
        {
            var data = BuildData(operationType, deviceType, operatingSystem, browser, deviceModel);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує вхідні значення даних пристрою та тип операції
        /// у дані для виконання правил валідації.
        ///
        /// (Combines the incoming device information values and operation type
        /// into the data used by validation rules.)
        /// </summary>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="deviceType">
        /// Тип пристрою з визначеного переліку.
        ///
        /// (The device type from the declared enumeration.)
        /// </param>
        /// <param name="operatingSystem">
        /// Назва операційної системи.
        ///
        /// (The operating system name.)
        /// </param>
        /// <param name="browser">
        /// Назва браузера.
        ///
        /// (The browser name.)
        /// </param>
        /// <param name="deviceModel">
        /// Модель пристрою.
        ///
        /// (The device model.)
        /// </param>
        /// <returns>
        /// Об’єкт даних валідації зі значеннями та контекстом операції.
        ///
        /// (The validation data object containing values and the operation context.)
        /// </returns>
        private static DeviceInfoValidationData BuildData(
            OperationType operationType,
            DeviceType deviceType,
            string operatingSystem,
            string browser,
            string deviceModel)
        {
            return new DeviceInfoValidationData()
            {
                DeviceType = deviceType,
                OperatingSystem = operatingSystem,
                Browser = browser,
                DeviceModel = deviceModel,
                OperationType = operationType
            };
        }
        #endregion
    }
}
