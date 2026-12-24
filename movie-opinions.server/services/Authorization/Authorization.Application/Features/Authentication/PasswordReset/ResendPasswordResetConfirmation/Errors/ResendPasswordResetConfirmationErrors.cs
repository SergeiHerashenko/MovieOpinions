using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation.Errors
{
    public static class ResendPasswordResetConfirmationErrors
    {
        public static Error PasswordResetNotFound<TType>()
            => new(
                ApplicationErrorCodes.ResendPasswordReset.PasswordResetNotFound,
                "Reset password was not found for the supplied flow token. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error PasswordResetIsExpired<TType>()
            => new(
                ApplicationErrorCodes.ResendPasswordReset.PasswordResetIsExpired,
                "Reset password has expired. Confirmation cannot be resent. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
