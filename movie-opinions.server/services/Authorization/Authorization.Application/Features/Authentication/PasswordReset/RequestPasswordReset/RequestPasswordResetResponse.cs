using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    /// <summary>
    /// Представляє результат успішного початку відновлення пароля та дані для продовження сценарію.
    ///
    /// (Represents successful password reset initiation and the data needed to continue the workflow.)
    /// </summary>
    public class RequestPasswordResetResponse
    {
        /// <summary>
        /// Наступна дія клієнта відповідно до типу логіна.
        ///
        /// (The next client action according to the login type.)
        /// </summary>
        public PasswordResetNextStep NextStep { get; }

        /// <summary>
        /// Конфіденційний токен для продовження сценарію відновлення пароля; не підтверджує володіння логіном.
        ///
        /// (The confidential token for continuing the password reset workflow; it does not prove login
        /// ownership.)
        /// </summary>
        /// <remarks>
        /// Значення токена не повинно потрапляти до журналу.
        ///
        /// (The token value must not be logged.)
        /// </remarks>
        public string PasswordResetFlowToken { get; }

        /// <summary>
        /// Ініціалізує результат початку відновлення пароля.
        ///
        /// (Initializes the password reset initiation response.)
        /// </summary>
        /// <param name="nextStep">
        /// Наступний крок клієнта.
        ///
        /// (The client's next step.)
        /// </param>
        /// <param name="passwordResetFlowToken">
        /// Токен сценарію відновлення пароля.
        ///
        /// (The password reset flow token.)
        /// </param>
        public RequestPasswordResetResponse(PasswordResetNextStep nextStep, string passwordResetFlowToken)
        {
            NextStep = nextStep;
            PasswordResetFlowToken = passwordResetFlowToken;
        }
    }
}
