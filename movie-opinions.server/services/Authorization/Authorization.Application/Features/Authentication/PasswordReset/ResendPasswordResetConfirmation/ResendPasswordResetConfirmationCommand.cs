using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    /// <summary>
    /// Представляє запит на повторне надсилання сповіщення для наявного відновлення пароля.
    ///
    /// (Represents a request to resend a notification for an existing password reset.)
    /// </summary>
    public class ResendPasswordResetConfirmationCommand : IRequest<Result<ResendPasswordResetConfirmationResponse>>
    {
        /// <summary>
        /// Ідентифікатор наявного запиту на відновлення пароля.
        ///
        /// (The identifier of the existing password reset request.)
        /// </summary>
        public Guid ResetPasswordId { get; }

        /// <summary>
        /// Створює команду повторного надсилання сповіщення.
        ///
        /// (Creates the notification resend command.)
        /// </summary>
        /// <param name="resetPasswordId">
        /// Ідентифікатор запиту на відновлення пароля.
        ///
        /// (The password reset request identifier.)
        /// </param>
        public ResendPasswordResetConfirmationCommand(Guid resetPasswordId)
        {
            ResetPasswordId = resetPasswordId;
        }
    }
}
