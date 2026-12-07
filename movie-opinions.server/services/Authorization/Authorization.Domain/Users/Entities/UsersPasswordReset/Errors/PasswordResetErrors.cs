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
                "",
                ErrorType.Forbidden
            );

        public static Error EmptyReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.EmptyReset,
                "",
                ErrorType.Validation
            );

        public static Error NotFoundReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.NotFoundReset,
                "",
                ErrorType.NotFound
            );
    }
}
