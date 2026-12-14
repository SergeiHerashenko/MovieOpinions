using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Validation.Interfaces;

namespace Authorization.Domain.Common.Validation
{
    /// <summary>
    /// Виконує доменні правила за зростанням пріоритету.
    /// Повертає невдалий результат із першим виявленим порушенням
    /// або успішний результат, якщо всі правила виконані.
    ///
    /// (Executes domain rules in ascending priority order.
    /// Returns a failed result containing the first detected violation,
    /// or a successful result when all rules succeed.)
    /// </summary>
    /// <typeparam name="TData">
    /// Тип даних, які перевіряють правила.
    ///
    /// (The data type validated by the rules.)
    /// </typeparam>
    /// <typeparam name="TFailure">
    /// Тип опису виявленого порушення.
    ///
    /// (The type describing a detected validation failure.)
    /// </typeparam>
    internal sealed class ValidationOrchestrator<TData, TFailure>
        where TData : class, IValidationData
        where TFailure : class, IValidationFailure
    {
        /// <summary>
        /// Правила, впорядковані за пріоритетом під час створення оркестратора.
        ///
        /// (The rules ordered by priority when the orchestrator is created.)
        /// </summary>
        private readonly IReadOnlyCollection<IValidationRule<TData, TFailure>> _rules;

        /// <summary>
        /// Створює оркестратор і впорядковує передані правила
        /// за зростанням їхнього пріоритету.
        ///
        /// (Creates the orchestrator and orders the supplied rules
        /// by ascending priority.)
        /// </summary>
        /// <param name="rules">
        /// Ненульова й непорожня колекція правил без елементів null.
        ///
        /// (A non-null, non-empty rule collection containing no null entries.)
        /// </param>
        /// <exception cref="DomainInvalidOperationException">
        /// Колекція правил відсутня, порожня або містить елементи null.
        ///
        /// (The rule collection is null, empty, or contains null entries.)
        /// </exception>
        public ValidationOrchestrator(IReadOnlyCollection<IValidationRule<TData, TFailure>> rules)
        {
            if (rules is null || rules.Count == 0 || rules.Any(rule => rule is null))
            {
                throw DomainInvalidOperationException.PreconditionFailed<ValidationOrchestrator<TData, TFailure>>(
                    nameof(ValidationOrchestrator<TData, TFailure>),
                    "A non-empty validation rule collection containing no null entries.",
                    OperationType.Create,
                    context: new Dictionary<string, object>
                    {
                        ["RulesIsNull"] = rules is null,
                        ["RuleCount"] = rules?.Count ?? 0
                    }
                );
            }

            _rules = rules
                .OrderBy(r => (int)r.Priority)
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Виконує правила послідовно до першої невдалої перевірки.
        ///
        /// (Executes rules sequentially until the first failure.)
        /// </summary>
        /// <param name="value">
        /// Дані для перевірки.
        ///
        /// (The data to validate.)
        /// </param>
        /// <returns>
        /// Невдалий результат із першим виявленим порушенням
        /// або успішний результат, якщо всі правила виконані.
        ///
        /// (A failed result containing the first detected violation,
        /// or a successful result when all rules succeed.)
        /// </returns>
        public ValidationResult<TFailure> Validate(TData value)
        {
            foreach (var rule in _rules)
            {
                var validationResult = rule.Validate(value);

                if (validationResult.IsInvalid)
                {
                    return validationResult;
                }
            }

            return ValidationResult<TFailure>.Valid();
        }
    }
}
