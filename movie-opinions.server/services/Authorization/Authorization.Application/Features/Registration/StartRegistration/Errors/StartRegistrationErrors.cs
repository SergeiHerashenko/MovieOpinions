using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration.Errors
{
    /// <summary>
    /// Створює очікувані помилки сценарію початку реєстрації.
    ///
    /// (Creates expected errors for the registration-start flow.)
    /// </summary>
    /// <remarks>
    /// Повідомлення призначені для внутрішньої діагностики; користувацький текст формує API за кодом помилки.
    ///
    /// (Messages are for internal diagnostics; the API builds user-facing text from the error code.)
    /// </remarks>
    public static class StartRegistrationErrors
    {
        public static Error UserAlreadyExists<TType>()
            => new(
                ApplicationErrorCodes.StartRegistration.UserAlreadyExists,
                "Registration cannot be started because a user with the specified login already exists. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
