using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Представляє команду завершення реєстрації за токеном сценарію та кодом підтвердження.
    ///
    /// (Represents a registration completion command using a flow token and confirmation code.)
    /// </summary>
    public class ConfirmRegistrationCommand : IRequest<Result<ConfirmRegistrationResponse<Guid>>>
    {
        /// <summary>
        /// Токен сценарію незавершеної реєстрації.
        ///
        /// (The pending-registration flow token.)
        /// </summary>
        public string RegistrationToken { get; }

        /// <summary>
        /// Код підтвердження, отриманий користувачем.
        ///
        /// (The confirmation code received by the user.)
        /// </summary>
        public string VerificationValue { get; }

        /// <summary>
        /// Ініціалізує команду підтвердження реєстрації.
        ///
        /// (Initializes the registration confirmation command.)
        /// </summary>
        /// <param name="registrationToken">
        /// Сирий токен сценарію, наданий клієнтом.
        ///
        /// (The raw client-supplied flow token.)
        /// </param>
        /// <param name="verificationValue">
        /// Код підтвердження, наданий користувачем.
        ///
        /// (The user-supplied confirmation code.)
        /// </param>
        public ConfirmRegistrationCommand(string registrationToken, string verificationValue)
        {
            RegistrationToken = registrationToken;
            VerificationValue = verificationValue;
        }
    }
}
