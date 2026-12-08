using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersDeletion.Errors
{
    /// <summary>
    /// Містить очікувані помилки операцій, пов’язаних із видаленням користувача.
    ///
    /// (Contains expected failures related to user deletion operations.)
    /// </summary>
    public static class UserDeletionErrors
    {
        public static Error AlreadyRestored<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserAlreadyRestored,
                $"User account has already been restored. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        public static Error RestorationPeriodExpired<TType>()
            => new(
                DomainErrorCodes.UserDeletion.RestorationPeriodExpired,
                $"The account restoration period has expired. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error CannotPermanentlyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.CannotPermanentlyDeleted,
                $"User account cannot be permanently deleted because the restoration period " +
                $"has not yet expired. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error AlreadyPermanentlyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.AlreadyPermanentlyDeleted,
                $"User account has already been permanently deleted. " +
                 $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error UserNotDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserNotDeleted,
                $"User is not in the deleted state. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        public static Error UserAlreadyDeleted<TType>()
            => new(
                DomainErrorCodes.UserDeletion.UserAlreadyDeleted,
                $"User account is already deleted. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
