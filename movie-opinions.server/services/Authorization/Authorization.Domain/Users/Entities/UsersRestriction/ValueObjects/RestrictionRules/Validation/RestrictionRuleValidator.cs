using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation;

namespace Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Validation
{
    /// <summary>
    /// Координує повний набір правил валідації RestrictionRule
    /// та формує потрібне представлення виявленої помилки.
    ///
    /// (Coordinates the complete RestrictionRule validation rule set
    /// and produces the required representation of a detected failure.)
    /// </summary>
    internal static partial class RestrictionRuleValidator
    {
        #region Rules
        /// <summary>
        /// Містить правила перевірки назви та тривалості обмеження,
        /// упорядковані за пріоритетом.
        ///
        /// (Contains restriction name and duration validation rules
        /// ordered by priority.)
        /// </summary>
        private static readonly ValidationOrchestrator<
            RestrictionRuleValidationData,
            ValidationFailure> _validation = new(
                [
                    new RequiredNameRule(),
                    new MinDurationMinutesRule()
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
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult із
        /// першою доменною помилкою.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the first domain error.)
        /// </returns>
        internal static ValidationResult<Error> ValidateForError(
            OperationType operationType,
            string name,
            int durationMinutes)
        {
            var data = BuildData(operationType, name, durationMinutes);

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
        /// Операція, для якої створюється виняток.
        ///
        /// (The operation for which the exception is created.)
        /// </param>
        /// <param name="name">
        /// Відновлена назва правила.
        ///
        /// (The restored restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Відновлена тривалість у хвилинах.
        ///
        /// (The restored restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Успішний ValidationResult без порушення або невдалий ValidationResult зі
        /// створеним об’єктом винятку; результат не є null.
        ///
        /// (A valid ValidationResult with no failure, or an invalid ValidationResult
        /// containing the constructed exception object; the result is never null.)
        /// </returns>
        internal static ValidationResult<Exception> ValidateForException(
            OperationType operationType,
            string name,
            int durationMinutes)
        {
            var data = BuildData(operationType, name, durationMinutes);

            return DomainValidationExecutor.ValidateForException(_validation, data);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Об’єднує вхідні значення правила обмеження та тип операції
        /// у дані для виконання правил валідації.
        ///
        /// (Combines the incoming restriction rule values and operation type
        /// into the data used by validation rules.)
        /// </summary>
        /// <param name="operationType">
        /// Тип доменної операції для діагностики.
        ///
        /// (The domain operation type used in diagnostics.)
        /// </param>
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Об’єкт даних валідації зі значеннями та контекстом операції.
        ///
        /// (The validation data object containing values and the operation context.)
        /// </returns>
        private static RestrictionRuleValidationData BuildData(
            OperationType operationType,
            string name,
            int durationMinutes)
        {
            return new RestrictionRuleValidationData()
            {
                OperationType = operationType,
                Name = name,
                DurationMinutes = durationMinutes
            };
        }
        #endregion
    }
}
