namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    /// <summary>
    /// Містить токен сценарію відновлення пароля після успішного підтвердження запиту.
    ///
    /// (Contains the password reset flow token after successful request confirmation.)
    /// </summary>
    /// <remarks>
    /// Токен призначений для наступного етапу встановлення нового пароля.
    ///
    /// (The token is intended for the subsequent new-password submission step.)
    /// </remarks>
    public class ConfirmPasswordResetRequestResponse
    {
        /// <summary>
        /// Секретний токен для подальшого виконання сценарію відновлення пароля.
        ///
        /// (The secret token for the subsequent password reset operation.)
        /// </summary>
        public string PasswordResetFlowToken { get; }

        /// <summary>
        /// Створює відповідь з отриманим токеном сценарію.
        ///
        /// (Creates the response containing the retrieved flow token.)
        /// </summary>
        /// <param name="passwordResetFlowToken">
        /// Значення токена сценарію відновлення пароля.
        ///
        /// (The password reset flow token value.)
        /// </param>
        public ConfirmPasswordResetRequestResponse(string passwordResetFlowToken)
        {
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
