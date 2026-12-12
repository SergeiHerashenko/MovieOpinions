using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.Errors
{
    /// <summary>
    /// Створює очікувані помилки виконання операцій потоку скидання пароля.
    ///
    /// (Creates expected errors for password reset flow operations.)
    /// </summary>
    public static class PasswordResetErrors
    {
        public static Error ExpiredReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.ExpiredReset,
                $"Password reset operation failed for type '{typeof(TType).Name}': " +
                "the reset flow has expired.",
                ErrorType.Forbidden
            );

        public static Error AlreadyExistsReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.ResetAlreadyExists,
                $"An active password reset request already exists. Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );

        public static Error EmptyReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.EmptyReset,
                $"The user has no current password reset request. Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );

        public static Error NotFoundReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.NotFoundReset,
                $"The requested password reset does not match the user's current request. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
