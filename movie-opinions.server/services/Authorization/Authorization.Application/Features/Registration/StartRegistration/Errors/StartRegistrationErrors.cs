using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration.Errors
{
    /// <summary>
    /// Надає фабрики очікуваних прикладних помилок початку реєстрації.
    ///
    /// (Provides factories for expected application errors during registration start.)
    /// </summary>
    public static class StartRegistrationErrors
    {
        /// <summary>
        /// Створює помилку конфлікту, якщо користувач із заданим логіном вже існує.
        ///
        /// (Creates a conflict error when a user with the specified login already exists.)
        /// </summary>
        /// <typeparam name="TType">
        /// Тип викликача для діагностичного контексту.
        ///
        /// (The caller type for diagnostic context.)
        /// </typeparam>
        /// <returns>
        /// Помилка конфлікту наявного облікового запису.
        ///
        /// (The existing account conflict error.)
        /// </returns>
        public static Error UserAlreadyExists<TType>()
            => new(
                ApplicationErrorCodes.StartRegistration.UserAlreadyExists,
                "Registration cannot be started because a user with the specified login already exists. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
