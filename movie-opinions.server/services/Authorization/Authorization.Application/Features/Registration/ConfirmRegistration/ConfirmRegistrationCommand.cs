using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Містить токен потоку та перевірочне значення для підтвердження реєстрації.
    ///
    /// (Contains the flow token and verification value used to confirm registration.)
    /// </summary>
    public class ConfirmRegistrationCommand : IRequest<Result<ConfirmRegistrationResponse<Guid>>>
    {
        /// <summary>
        /// Рядковий токен незавершеного реєстраційного потоку, отриманий від клієнта.
        ///
        /// (The pending-registration flow token received from the client.)
        /// </summary>
        public string RegistrationToken { get; }

        /// <summary>
        /// Надане клієнтом значення підтвердження для перевірки зовнішнім сервісом.
        ///
        /// (The client-supplied confirmation value to be checked by the external service.)
        /// </summary>
        public string VerificationValue { get; }

        public ConfirmRegistrationCommand(
            string registrationToken,
            string verificationValue)
        {
            RegistrationToken = registrationToken;
            VerificationValue = verificationValue;
        }
    }
}
