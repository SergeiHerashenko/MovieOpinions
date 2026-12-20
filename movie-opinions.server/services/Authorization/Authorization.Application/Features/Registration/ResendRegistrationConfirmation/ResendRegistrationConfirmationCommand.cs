using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Представляє команду повторного надсилання підтвердження незавершеної реєстрації.
    ///
    /// (Represents a command to resend pending-registration confirmation.)
    /// </summary>
    public class ResendRegistrationConfirmationCommand : IRequest<Result<ResendRegistrationConfirmationResponse>>
    {
        /// <summary>
        /// Токен сценарію незавершеної реєстрації.
        ///
        /// (The pending-registration flow token.)
        /// </summary>
        public string RegistrationFlowToken { get; }

        /// <summary>
        /// Ініціалізує команду повторного надсилання підтвердження.
        ///
        /// (Initializes the resend confirmation command.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Сирий токен сценарію, наданий клієнтом.
        ///
        /// (The raw client-supplied flow token.)
        /// </param>
        public ResendRegistrationConfirmationCommand(string registrationFlowToken)
        {
            RegistrationFlowToken = registrationFlowToken;
        }
    }
}
