using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword
{
    /// <summary>
    /// Координує перевірку поточних вимог до нового пароля
    /// та повертає успішний результат або результат
    /// із першою виявленою доменною помилкою.
    ///
    /// Використовується методом PlainPassword.Create.
    /// Перевірка введеного пароля через PlainPassword.Parse
    /// виконується окремо без застосування цих правил.
    ///
    /// (Coordinates validation of the current new-password requirements
    /// and returns either a successful result or a result
    /// containing the first detected domain error.
    ///
    /// Used by PlainPassword.Create.
    /// Input-password validation through PlainPassword.Parse
    /// is performed separately without applying these rules.)
    /// </summary>
    internal static partial class PlainPasswordValidator
    {
        #region Rules
        /// <summary>
        /// Містить упорядкований набір правил перевірки пароля
        /// у відкритому вигляді.
        ///
        /// (Contains the ordered plaintext-password validation-rule set.)
        /// </summary>
        private static readonly
            ValidationOrchestrator<PlainPasswordValidationData, ErrorValidationFailure> _validation = new(
                [
                    new RequiredRule(),
                    new LowercaseLetterRequiredRule(),
                    new UppercaseLetterRequiredRule(),
                    new DigitRequiredRule(),
                    new TooLongPlainPasswordRule(),
                    new TooShortPlainPasswordRule()
                ]
            );
        #endregion

        #region Validation
        /// <summary>
        /// Перевіряє новий пароль і формує результат перевірки.
        ///
        /// Тип операції використовується як діагностичний контекст,
        /// якщо порушено внутрішню передумову правила.
        ///
        /// (Validates a new password and produces a validation result.
        ///
        /// The operation type is used as diagnostic context
        /// when an internal rule precondition is violated.)
        /// </summary>
        /// <param name="operationType">
        /// Операція, під час якої виконується перевірка.
        ///
        /// (The operation during which validation is performed.)
        /// </param>
        /// <param name="value">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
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
        /// або порядок виконання правил валідації.
        ///
        /// (Thrown when an internal precondition or the validation-rule
        /// execution order is violated.)
        /// </exception>
        internal static ValidationResult<Error> ValidateForError(OperationType operationType, string value)
        {
            var data = new PlainPasswordValidationData()
            {
                OperationType = operationType,
                Value = value
            };

            return DomainValidationExecutor.ValidateForError(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Створює виняток, що описує порушення внутрішньої
        /// передумови правила валідації.
        ///
        /// (Creates an exception describing a violated internal
        /// validation-rule precondition.)
        /// </summary>
        /// <param name="sourceContext">
        /// Назва правила, у якому виявлено порушення передумови.
        ///
        /// (The name of the rule where the precondition violation was detected.)
        /// </param>
        /// <param name="operationType">
        /// Операція, під час якої виявлено порушення.
        ///
        /// (The operation during which the violation was detected.)
        /// </param>
        /// <returns>
        /// Створений об’єкт винятку, що описує порушення передумови.
        ///
        /// (The constructed exception object describing the precondition violation.)
        /// </returns>
        private static DomainInvalidOperationException CreatePreconditionException(
            string sourceContext,
            OperationType operationType)
        {
            return DomainInvalidOperationException.PreconditionFailed<PlainPassword>(
                sourceContext,
                nameof(RequiredRule),
                operationType,
                context: new Dictionary<string, object>
                {
                    ["FieldName"] = nameof(PlainPassword.Value)
                }
            );
        }
        #endregion
    }
}
