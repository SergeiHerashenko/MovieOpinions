using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects;

namespace Authorization.Domain.Users.Entities.UsersRestriction.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних доменних помилок,
    /// пов’язаних із валідацією правила обмеження
    /// та переходами стану обмеження користувача.
    ///
    /// (Provides factories for expected domain errors related
    /// to restriction rule validation and user restriction
    /// status transitions.)
    /// </summary>
    public static class RestrictionErrors
    {
        public static Error NotFoundRestriction<TType>(IEnumerable<UserRestrictionId> missingIds)
            => new(
                DomainErrorCodes.Restriction.NotFoundRestriction,
                $"Restrictions were not found. " +
                $"Missing identifiers: [{string.Join(", ", missingIds.Select(x => x.Value))}]. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error DuplicateRestrictionIdentifiers<TType>()
            => new(
                DomainErrorCodes.Restriction.DuplicateRestrictionIdentifiers,
                $"Restriction list contains duplicate identifiers. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
