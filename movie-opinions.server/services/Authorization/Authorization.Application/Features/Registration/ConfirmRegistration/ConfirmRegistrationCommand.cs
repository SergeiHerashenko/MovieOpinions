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

        /// <summary>
        /// Зберігає токен потоку та значення підтвердження реєстрації.
        ///
        /// (Stores the flow token and registration verification value.)
        /// </summary>
        /// <param name="registrationToken">
        /// Токен потоку реєстрації у вхідному рядковому вигляді.
        ///
        /// (The registration flow token as supplied in the request.)
        /// </param>
        /// <param name="verificationValue">
        /// Код або інше значення для перевірки підтвердження.
        ///
        /// (The code or other value used to verify confirmation.)
        /// </param>
        public ConfirmRegistrationCommand(
            string registrationToken,
            string verificationValue)
        {
            RegistrationToken = registrationToken;
            VerificationValue = verificationValue;
        }
    }
}
