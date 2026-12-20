using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Errors
{
    /// <summary>
    /// Містить фабрики очікуваних прикладних помилок підтвердження реєстрації.
    ///
    /// (Contains expected application error factories for registration confirmation.)
    /// </summary>
    public static class ConfirmRegistrationErrors
    {
        /// <summary>
        /// Створює помилку відсутності незавершеної реєстрації за переданим токеном.
        ///
        /// (Creates the error for a missing pending registration identified by the supplied token.)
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
        public static Error NotFoundToken<TType>()
            => new(
                ApplicationErrorCodes.ConfirmRegistration.NotFoundToken,
                "Registration confirmation failed because no pending registration " +
                $"was found for the supplied flow token. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        /// <summary>
        /// Створює помилку, яка вказує на необхідність встановлення та відновлення стану реєстрації перед повтором.
        ///
        /// (Creates the error indicating that registration state must be established and recovered before retry.)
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
        public static Error RecoveryRequired<TType>()
            => new(
                ApplicationErrorCodes.ConfirmRegistration.RecoveryRequired,
                $"Registration confirmation requires recovery before retrying. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
