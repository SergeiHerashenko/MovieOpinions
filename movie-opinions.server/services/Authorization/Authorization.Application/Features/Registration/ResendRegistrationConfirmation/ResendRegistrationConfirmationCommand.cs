using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    /// <summary>
    /// Запитує повторне надсилання підтвердження для вказаного реєстраційного потоку.
    ///
    /// (Requests resending confirmation for the specified registration flow.)
    /// </summary>
    public class ResendRegistrationConfirmationCommand : IRequest<Result<ResendRegistrationConfirmationResponse>>
    {
        /// <summary>
        /// Рядковий токен поточної незавершеної реєстрації.
        ///
        /// (The current pending-registration flow token as a string.)
        /// </summary>
        public string RegistrationFlowToken { get; }

        /// <summary>
        /// Зберігає отриманий рядковий flow token для повторного надсилання.
        ///
        /// (Stores the supplied flow-token string for the resend request.)
        /// </summary>
        public ResendRegistrationConfirmationCommand(string registrationFlowToken)
        {
            RegistrationFlowToken = registrationFlowToken;
        }
    }
}
