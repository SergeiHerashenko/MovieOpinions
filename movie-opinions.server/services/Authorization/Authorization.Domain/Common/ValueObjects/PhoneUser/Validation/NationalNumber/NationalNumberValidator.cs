using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.NationalNumber
{
    /// <summary>
    /// Координує перевірки національної частини телефонного номера
    /// та перетворення порушень на помилки або винятки.
    ///
    /// (Coordinates national phone-number validation
    /// and conversion of violations into errors or exceptions.)
    /// </summary>
    internal static partial class NationalNumberValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил валідації
        /// національного телефонного номера.
        ///
        /// (Contains the ordered national telephone-number
        /// validation-rule set.)
        /// </summary>
        private static readonly
            ValidationOrchestrator<NationalNumberValidationData, ValidationFailure> _validation = new(
                [
                    new RequiredRule(),
                    new FormatNationalNumberRule(),
                    new TooLongNationalNumberRule(),
                    new TooShortNationalNumberRule()
                ]
            );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє представлення національного номера та формує
        /// результат із доменною помилкою, якщо виявлено порушення.
        ///
        /// (Validates the national-number representation and produces
        /// a result containing a domain error if a violation is detected.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується валідація.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Зовнішнє представлення національного номера.
        ///
        /// (The external national-number representation.)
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
        /// (Thrown when an internal precondition or the validation-rule
        /// execution order is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }

        /// <summary>
        /// Перевіряє збережений національний номер і для звичайного
        /// порушення створює об’єкт доменного винятку, не кидаючи його.
        ///
        /// Винятки порушення внутрішніх передумов правил
        /// передаються безпосередньо виклику.
        ///
        /// (Validates a persisted national number and creates a domain
        /// exception object for a regular validation failure without throwing it.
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
        /// Збережене значення національного номера.
        ///
        /// (The persisted national-number value.)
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
        /// (Thrown when an internal precondition or the validation-rule
        /// execution order is violated.)
        /// </exception>
        internal static ValidationResult<Exception> ValidateForException(OperationType operationType, string value)
        {
            var data = BuildData(operationType, value);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує представлення національного номера та тип доменної
        /// операції у дані для виконання правил валідації.
        ///
        /// (Combines the national-number representation and domain operation type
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
        private static NationalNumberValidationData BuildData(OperationType operationType, string value)
        {
            return new NationalNumberValidationData()
            {
                OperationType = operationType,
                Value = value
            };
        }
        #endregion
    }
}
