using Authorization.Application.Features.Registration.StartRegistration.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    /// <summary>
    /// Представляє відповідь успішного початку реєстрації з наступним кроком і токеном потоку.
    ///
    /// (Represents a successful registration-start response with the next step and flow token.)
    /// </summary>
    public class StartRegistrationResponse
    {
        /// <summary>
        /// Наступний крок для клієнта.
        ///
        /// (The client’s next step.)
        /// </summary>
        public StartRegistrationNextStep NextStep { get; }

        /// <summary>
        /// Текстовий токен актуального потоку реєстрації.
        ///
        /// (The textual token of the current registration flow.)
        /// </summary>
        public string RegistrationFlowToken { get; }

        /// <summary>
        /// Ініціалізує відповідь із наступним кроком і токеном потоку.
        ///
        /// (Initializes the response with the next step and flow token.)
        /// </summary>
        /// <param name="nextStep">
        /// Наступний крок реєстрації.
        ///
        /// (The next registration step.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Текстове значення чинного токена потоку реєстрації.
        ///
        /// (The textual value of the current registration flow token.)
        /// </param>
        private StartRegistrationResponse(StartRegistrationNextStep nextStep, string registrationFlowToken)
        {
            NextStep = nextStep;
            RegistrationFlowToken = registrationFlowToken;
        }

        /// <summary>
        /// Створює відповідь успішного початку реєстрації.
        ///
        /// (Creates a successful registration-start response.)
        /// </summary>
        /// <param name="nextStep">
        /// Наступний крок реєстрації.
        ///
        /// (The next registration step.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Текстове значення чинного токена потоку реєстрації.
        ///
        /// (The textual value of the current registration flow token.)
        /// </param>
        /// <returns>
        /// Створена відповідь.
        ///
        /// (The created response.)
        /// </returns>
        public static StartRegistrationResponse Create(
            StartRegistrationNextStep nextStep,
            string registrationFlowToken)
            => new(nextStep, registrationFlowToken);
    }
}
