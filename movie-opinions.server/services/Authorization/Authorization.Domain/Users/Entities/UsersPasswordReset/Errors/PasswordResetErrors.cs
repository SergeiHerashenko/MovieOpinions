using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.Errors
{
    public static class PasswordResetErrors
    {
        public static Error ExpiredReset<TType>()
            => new(
                DomainErrorCodes.PasswordReset.ExpiredReset,
                "",
                ErrorType.Forbidden
            );
    }
}
