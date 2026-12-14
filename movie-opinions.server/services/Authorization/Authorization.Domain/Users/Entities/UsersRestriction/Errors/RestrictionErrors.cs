using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersRestriction.Errors
{
    /// <summary>
    /// Фабрики очікуваних помилок відсутніх обмежень та повторюваних ідентифікаторів
    /// у запиті.
    ///
    /// (Factories for expected missing-restriction and duplicate-request-identifier
    /// errors.)
    /// </summary>
    public static class RestrictionErrors
    {
        /// <summary>
        /// Створює очікувану помилку для випадку відсутності запитаних обмежень.
        ///
        /// (Creates an expected error for missing requested restrictions.)
        /// </summary>
        /// <typeparam name="TType">
        /// Доменний тип, для якого формується результат або діагностика.
        ///
        /// (The domain type for which the result or diagnostics is created.)
        /// </typeparam>
        /// <param name="missingIds">
        /// Ідентифікатори обмежень, до яких належить перевірка або повідомлення.
        ///
        /// (The restriction identifiers relevant to the validation or message.)
        /// </param>
        /// <returns>
        /// Помилка категорії NotFound зі стабільним доменним кодом.
        ///
        /// (An error in the NotFound category with a stable domain code.)
        /// </returns>
        public static Error NotFoundRestriction<TType>(IEnumerable<UserRestrictionId> missingIds)
            => new(
                DomainErrorCodes.Restriction.NotFoundRestriction,
                $"Restrictions were not found. " +
                $"Missing identifiers: [{string.Join(", ", missingIds.Select(x => x.Value))}]. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює очікувану помилку для випадку повторюваних ідентифікаторів у запиті
        /// зняття обмежень.
        ///
        /// (Creates an expected error for duplicate identifiers in a restriction removal
        /// request.)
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
        public static Error DuplicateRestrictionIdentifiers<TType>()
            => new(
                DomainErrorCodes.Restriction.DuplicateRestrictionIdentifiers,
                $"Restriction list contains duplicate identifiers. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
