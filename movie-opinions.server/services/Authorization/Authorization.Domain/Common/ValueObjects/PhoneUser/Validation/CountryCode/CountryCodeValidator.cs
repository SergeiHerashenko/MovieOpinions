using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.CountryCode
{
    /// <summary>
    /// Координує правила синтаксичної валідації міжнародного
    /// телефонного коду та формує потрібне представлення
    /// першого виявленого порушення.
    ///
    /// Валідатор не перевіряє належність значення до переліку
    /// фактично призначених міжнародних телефонних кодів.
    ///
    /// (Coordinates syntactic validation rules for an international
    /// telephone country code and produces the required representation
    /// of the first detected failure.
    ///
    /// The validator does not verify that the value belongs to the list
    /// of assigned international telephone country codes.)
    /// </summary>
    internal static partial class CountryCodeValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил валідації
        /// міжнародного телефонного коду.
        ///
        /// (Contains the ordered validation-rule set
        /// for an international telephone country code.)
        /// </summary>
        private static readonly ValidationOrchestrator<CountryCodeValidationData, ValidationFailure> _validation = new(
            [
                new RequiredRule(),
                new FormatCountryCodeRule(),
                new TooLongCountryCodeRule(),
                new TooShortCountryCodeRule()
            ]
        );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє телефонний код країни та формує результат
        /// із доменною помилкою, якщо виявлено порушення.
        ///
        /// (Validates the telephone country code and produces a result
        /// containing a domain error if a violation is detected.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Нормалізоване значення телефонного коду.
        ///
        /// (The normalized country calling code.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо всі правила виконані,
        /// або невдалий результат із доменною помилкою першого порушення.
        ///
        /// (A successful result when all rules succeed,
        /// or a failed result containing the domain error for the first violation.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal precondition or the validation-rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }

        /// <summary>
        /// Перевіряє збережений телефонний код і для звичайного порушення
        /// створює відповідний об’єкт доменного винятку, не кидаючи його.
        ///
        /// Винятки порушення внутрішніх передумов правил
        /// передаються безпосередньо виклику.
        ///
        /// (Validates a persisted telephone country code and creates
        /// the corresponding domain exception object for a regular
        /// validation failure without throwing it.
        ///
        /// Internal rule-precondition exceptions propagate directly
        /// to the caller.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Збережене значення телефонного коду.
        ///
        /// (The persisted country calling code.)
        /// </param>
        /// <returns>
        /// Успішний результат, якщо всі правила виконані,
        /// або невдалий результат зі створеним об’єктом винятку
        /// для першого виявленого порушення.
        ///
        /// (A successful result when all rules succeed,
        /// or a failed result containing the exception object
        /// created for the first detected violation.)
        /// </returns>
        /// <exception cref="DomainInvalidOperationException">
        /// Виникає, якщо порушено внутрішню передумову
        /// або порядок виконання правил.
        ///
        /// (Thrown when an internal precondition or the validation-rule execution order is violated.)
        /// </exception>
        internal static ValidationResult<Exception> ValidateForException(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує значення телефонного коду країни та тип доменної
        /// операції у дані для виконання правил валідації.
        ///
        /// (Combines the country calling code and domain operation type
        /// into the data used by validation rules.)
        /// </summary>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="value">
        /// Значення, яке перевіряється або зберігається відповідною операцією.
        ///
        /// (The value validated or stored by the corresponding operation.)
        /// </param>
        /// <returns>
        /// Об’єкт даних валідації зі значеннями та контекстом операції.
        ///
        /// (The validation data object containing values and the operation context.)
        /// </returns>
        private static CountryCodeValidationData BuildData(OperationType operationType, string value)
        {
            return new CountryCodeValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
