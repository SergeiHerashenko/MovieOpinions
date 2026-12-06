using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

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
    }
}
