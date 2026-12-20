using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних помилок повторного надсилання підтвердження.
    ///
    /// (Contains expected resend confirmation error factories.)
    /// </summary>
    public static class ResendRegistrationConfirmationErrors
    {
        /// <summary>
        /// Створює помилку відсутності незавершеної реєстрації за токеном.
        ///
        /// (Creates the error for a missing pending registration identified by the token.)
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
        public static Error RegistrationNotFound<TType>()
            => new(
                ApplicationErrorCodes.ResendRegistration.RegistrationNotFound,
                "Pending registration was not found for the supplied flow token. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює помилку заборони повторного надсилання для простроченої реєстрації.
        ///
        /// (Creates the error denying a resend for an expired registration.)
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
        public static Error RegistrationIsExpired<TType>()
            => new(
                ApplicationErrorCodes.ResendRegistration.RegistrationIsExpired,
                "Pending registration has expired. Confirmation cannot be resent. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Forbidden
            );
    }
}
