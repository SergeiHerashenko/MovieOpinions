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
        public static Error EmptyRestrictionName<TType>()
            => new(
                DomainErrorCodes.Restriction.EmptyNameRestriction,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "the rule name is empty or missing.",
                ErrorType.Validation
            );

        public static Error InvalidDuration<TType>(int actualDurationMinutes)
            => new(
                DomainErrorCodes.Restriction.InvalidNumberMinutes,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "duration must be greater than zero minutes, but the actual value is " +
                $"{actualDurationMinutes}.",
                ErrorType.Validation
            );

        public static Error AlreadyRevoked<TType>()
            => new(
                DomainErrorCodes.Restriction.AlreadyRevoked,
                $"Restriction status transition failed for type '{typeof(TType).Name}': " +
                "the restriction has already been revoked.",
                ErrorType.Conflict
            );

        public static Error AlreadyCompleted<TType>()
            => new(
                DomainErrorCodes.Restriction.AlreadyCompleted,
                $"Restriction status transition failed for type '{typeof(TType).Name}': " +
                "the restriction has already been completed.",
                ErrorType.Conflict
            );

        public static Error NotFoundRestriction<TType>(IEnumerable<UserRestrictionId> missingIds)
            => new(
                DomainErrorCodes.RestrictionUser.NotFoundRestriction,
                $"Restrictions were not found. " +
                $"Missing identifiers: [{string.Join(", ", missingIds.Select(x => x.Value))}]. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error DuplicateRestrictionIdentifiers<TType>()
            => new(
                DomainErrorCodes.RestrictionUser.DuplicateRestrictionIdentifiers,
                $"Restriction list contains duplicate identifiers. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
