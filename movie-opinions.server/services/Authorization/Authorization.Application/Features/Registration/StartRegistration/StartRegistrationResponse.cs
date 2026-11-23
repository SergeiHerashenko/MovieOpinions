using Authorization.Application.Features.Registration.StartRegistration.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Передає наступний крок і токен незавершеної реєстрації.
    ///
    /// (Carries the next step and the pending registration flow token.)
    /// </summary>
    /// <remarks>
    /// Користувацький текст формує API на основі наступного кроку.
    ///
    /// (The API builds user-facing text based on the next step.)
    /// </remarks>
    public class StartRegistrationResponse
    {
        /// <summary>
        /// Наступний крок, який має виконати клієнт.
        ///
        /// (The next step the client should perform.)
        /// </summary>
        public StartRegistrationNextStep NextStep { get; }

        /// <summary>
        /// Токен для продовження реєстраційного потоку; не призначений для журналювання.
        ///
        /// (The token used to continue the registration flow; not intended for logging.)
        /// </summary>
        public string RegistrationFlowToken { get; }

        /// <summary>
        /// Зберігає наступний крок підтвердження та токен незавершеного потоку.
        ///
        /// (Stores the next confirmation step and the pending flow token.)
        /// </summary>
        private StartRegistrationResponse(
            StartRegistrationNextStep nextStep,
            string registrationFlowToken)
        {
            NextStep = nextStep;
            RegistrationFlowToken = registrationFlowToken;
        }

        /// <summary>
        /// Формує відповідь першого кроку реєстрації.
        ///
        /// (Builds the response for the first registration step.)
        /// </summary>
        public static StartRegistrationResponse Create(
            StartRegistrationNextStep nextStep,
            string registrationFlowToken)
            => new(
                nextStep,
                registrationFlowToken
            );
    }
}
