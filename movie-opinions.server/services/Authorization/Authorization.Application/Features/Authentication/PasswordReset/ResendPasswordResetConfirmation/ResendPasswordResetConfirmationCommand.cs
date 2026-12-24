using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Представляє команду повторного надсилання сповіщення для наявного запиту на відновлення пароля.
    ///
    /// (Represents a command to resend a notification for an existing password reset request.)
    /// </summary>
    public class ResendPasswordResetConfirmationCommand : IRequest<Result<ResendPasswordResetConfirmationResponse>>
    {
        /// <summary>
        /// Вхідне конфіденційне значення токена сценарію відновлення пароля.
        ///
        /// (The supplied confidential password reset flow token value.)
        /// </summary>
        /// <remarks>
        /// Значення токена не повинно потрапляти до журналу.
        ///
        /// (The token value must not be logged.)
        /// </remarks>
        public string PasswordResetFlowToken { get; }

        /// <summary>
        /// Ініціалізує команду повторного надсилання.
        ///
        /// (Initializes the resend confirmation command.)
        /// </summary>
        /// <param name="passwordResetFlowToken">
        /// Токен сценарію відновлення пароля.
        ///
        /// (The password reset flow token.)
        /// </param>
        public ResendPasswordResetConfirmationCommand(string passwordResetFlowToken)
        {
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
