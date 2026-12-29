using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    /// <summary>
    /// Представляє команду завершення відновлення пароля після підтвердження запиту.
    ///
    /// (Represents a command to complete password reset after the request has been verified.)
    /// </summary>
    /// <remarks>
    /// Містить ідентифікатор запиту, секретний токен відновлення, новий пароль та його підтвердження.
    /// Токен і обидва значення пароля не повинні потрапляти до журналу.
    ///
    /// (Contains the request identifier, secret reset token, new password, and password confirmation.
    /// The token and both password values must not be logged.)
    /// </remarks>
    public class CompletePasswordResetCommand : IRequest<Result>
    {
        /// <summary>
        /// Ідентифікатор запиту на відновлення пароля.
        ///
        /// (The password reset request identifier.)
        /// </summary>
        public Guid ResetPasswordId { get; }

        /// <summary>
        /// Секретний токен, отриманий після успішного підтвердження запиту на відновлення пароля.
        ///
        /// (The secret token received after successful confirmation of the password reset request.)
        /// </summary>
        public string PasswordResetFlowToken { get; }

        /// <summary>
        /// Новий пароль користувача у відкритому вигляді.
        ///
        /// (The user's new plaintext password.)
        /// </summary>
        public string NewPassword { get; }

        /// <summary>
        /// Повторно введений новий пароль для перевірки відповідності.
        ///
        /// (The repeated new password used to verify that both password entries match.)
        /// </summary>
        public string ConfirmNewPassword { get; }

        /// <summary>
        /// Зберігає вхідні дані для завершення відновлення пароля.
        ///
        /// (Stores the input required to complete password reset.)
        /// </summary>
        /// <param name="resetPasswordId">
        /// Ідентифікатор запиту на відновлення пароля.
        ///
        /// (The password reset request identifier.)
        /// </param>
        /// <param name="passwordResetFlowToken">
        /// Секретний токен відновлення пароля.
        ///
        /// (The secret password reset token.)
        /// </param>
        /// <param name="newPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <param name="confirmNewPassword">
        /// Повторно введений новий пароль у відкритому вигляді.
        ///
        /// (The repeated new plaintext password.)
        /// </param>
        public CompletePasswordResetCommand(
            Guid resetPasswordId,
            string passwordResetFlowToken,
            string newPassword,
            string confirmNewPassword)
        {
            ResetPasswordId = resetPasswordId;
            PasswordResetFlowToken = passwordResetFlowToken;
            NewPassword = newPassword;
            ConfirmNewPassword = confirmNewPassword;
        }
    }
}
