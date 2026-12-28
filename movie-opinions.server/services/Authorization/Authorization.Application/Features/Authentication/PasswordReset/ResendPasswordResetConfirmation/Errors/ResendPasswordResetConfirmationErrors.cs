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
        /// <summary>
        /// Створює помилку відсутності запиту на відновлення пароля за переданим ідентифікатором.
        ///
        /// (Creates the error for a missing password reset request identified by the supplied identifier.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Типізована помилка сценарію.
        ///
        /// (The typed workflow error.)
        /// </returns>
        public static Error PasswordResetNotFound<TType>()
            => new(
                ApplicationErrorCodes.ResendPasswordReset.PasswordResetNotFound,
                "Password reset request was not found for the supplied identifier. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює помилку заборони повторного надсилання для простроченого запиту на відновлення пароля.
        ///
        /// (Creates the error denying a resend for an expired password reset request.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип, у контексті якого виникла помилка.
        ///
        /// (The type in whose context the error occurred.)
        /// </typeparam>
        /// <returns>
        /// Типізована помилка сценарію.
        ///
        /// (The typed workflow error.)
        /// </returns>
        public static Error PasswordResetIsExpired<TType>()
            => new(
                ApplicationErrorCodes.ResendPasswordReset.PasswordResetIsExpired,
                "Reset password has expired. Confirmation cannot be resent. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
