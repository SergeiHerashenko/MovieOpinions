using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Errors
{
    /// <summary>
    /// Створює очікувані помилки сценарію підтвердження реєстрації.
    ///
    /// (Creates expected errors for registration confirmation.)
    /// </summary>
    /// <remarks>
    /// Повідомлення містять внутрішню діагностику; користувацький текст визначається за кодом помилки.
    ///
    /// (Messages contain internal diagnostics; user-facing text is selected by the error code.)
    /// </remarks>
    public static class ConfirmRegistrationErrors
    {
        public static Error NotFoundToken<TType>()
            => new(
                ApplicationErrorCodes.ConfirmRegistration.NotFoundToken,
                "Registration confirmation failed because no pending registration " +
                $"was found for the supplied flow token. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error RecoveryRequired<TType>()
            => new(
                ApplicationErrorCodes.ConfirmRegistration.RecoveryRequired,
                $"Registration confirmation requires recovery before retrying. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
