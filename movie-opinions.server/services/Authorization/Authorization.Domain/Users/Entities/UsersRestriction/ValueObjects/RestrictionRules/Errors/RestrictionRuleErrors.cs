using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Errors
{
    /// <summary>
    /// Фабрики очікуваних помилок назви та тривалості правила обмеження.
    ///
    /// (Factories for expected restriction rule name and duration errors.)
    /// </summary>
    public static class RestrictionRuleErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутньої назви правила обмеження.
        ///
        /// (Creates an expected error for a missing restriction rule name.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error EmptyRestrictionName<TType>()
            => new(
                DomainErrorCodes.RestrictionRule.EmptyNameRestriction,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "the rule name is empty or missing.",
                ErrorType.Validation
            );

        /// <summary>
        /// Створює очікувану помилку для випадку недодатної тривалості правила обмеження.
        ///
        /// (Creates an expected error for a non-positive restriction rule duration.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="actualDurationMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Помилка категорії Validation зі стабільним доменним кодом.
        ///
        /// (An error in the Validation category with a stable domain code.)
        /// </returns>
        public static Error InvalidDuration<TType>(int actualDurationMinutes)
            => new(
                DomainErrorCodes.RestrictionRule.InvalidNumberMinutes,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "duration must be greater than zero minutes, but the actual value is " +
                $"{actualDurationMinutes}.",
                ErrorType.Validation
            );
    }
}
