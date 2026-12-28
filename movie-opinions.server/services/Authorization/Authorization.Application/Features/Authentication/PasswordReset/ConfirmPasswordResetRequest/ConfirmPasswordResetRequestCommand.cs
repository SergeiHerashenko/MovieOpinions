using Authorization.Application.Common.Models;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    /// <summary>
    /// Представляє команду підтвердження запиту на відновлення пароля за допомогою верифікації.
    ///
    /// (Represents a command to confirm a password reset request through verification.)
    /// </summary>
    /// <remarks>
    /// Команда не містить нового пароля і не виконує його зміну.
    ///
    /// (The command does not contain a new password and does not change it.)
    /// </remarks>
    public class ConfirmPasswordResetRequestCommand
        : IRequest<Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>>
    {
        /// <summary>
        /// Ідентифікатор запиту на відновлення пароля, який необхідно підтвердити.
        ///
        /// (The identifier of the password reset request to confirm.)
        /// </summary>
        public Guid ResetPasswordId { get; }

        /// <summary>
        /// Значення коду, яке користувач передає для перевірки.
        ///
        /// (The verification code value supplied by the user.)
        /// </summary>
        public string VerificationValue { get; }

        /// <summary>
        /// Створює команду підтвердження запиту.
        ///
        /// (Creates the request confirmation command.)
        /// </summary>
        /// <param name="resetPasswordId">
        /// Ідентифікатор запиту на відновлення пароля.
        ///
        /// (The password reset request identifier.)
        /// </param>
        /// <param name="verificationValue">
        /// Значення для зовнішньої верифікації.
        ///
        /// (The value supplied for external verification.)
        /// </param>
        public ConfirmPasswordResetRequestCommand(Guid resetPasswordId, string verificationValue)
        {
            ResetPasswordId = resetPasswordId;
            VerificationValue = verificationValue;
        }
    }
}
