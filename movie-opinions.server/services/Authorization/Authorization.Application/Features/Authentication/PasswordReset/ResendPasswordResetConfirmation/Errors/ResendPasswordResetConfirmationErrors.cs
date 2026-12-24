using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних помилок відсутнього або простроченого запиту на відновлення пароля під
    /// час повторного надсилання сповіщення.
    ///
    /// (Contains expected error factories for a missing or expired password reset request during
    /// notification resend.)
    /// </summary>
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
