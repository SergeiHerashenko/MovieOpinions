using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.Users.Enums;

namespace Authorization.Domain.Users.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних доменних помилок, пов’язаних
    /// зі станом користувача, доступом, обмеженнями,
    /// незавершеними діями та токенами.
    ///
    /// (Provides factories for expected domain errors related
    /// to user state, access, restrictions, pending actions, and tokens.)
    /// </summary>
    public static class DomainUserErrors
    {
        public static Error UserDeleted<TType>()
            => new(
                DomainErrorCodes.AccessUser.UserDeleted,
                $"Access is denied because the user is deleted. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error UserBlocked<TType>()
            => new(
                DomainErrorCodes.AccessUser.UserBlocked,
                $"Access is denied because the user is blocked. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error EmptyRestrictionList<TType>()
            => new(
                DomainErrorCodes.RestrictionUser.EmptyRestrictionList,
                $"Restriction list is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        public static Error NotFoundRestrictionSession<TType>(RestrictionType restrictionType)
            => new(
                DomainErrorCodes.RestrictionSession.NotFoundSession,
                $"Restriction session was not found for restriction type '{restrictionType}'. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error NoUpdateNeeded<TType>()
            => new(
                DomainErrorCodes.PendingAction.NoUpdateNeeded,
                $"No update is needed for the requested pending action. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
