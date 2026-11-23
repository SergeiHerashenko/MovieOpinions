namespace Authorization.Application.Features.Registration.StartRegistration.Enums
{
    /// <summary>
    /// Визначає спосіб продовження реєстрації після її початку.
    ///
    /// (Identifies how registration should continue after it starts.)
    /// </summary>
    public enum StartRegistrationNextStep
    {
        /// <summary>
        /// Підтвердження через email.
        ///
        /// (Confirmation through email.)
        /// </summary>
        EmailConfirmation,

        /// <summary>
        /// Підтвердження через SMS.
        ///
        /// (Confirmation through SMS.)
        /// </summary>
        SmsConfirmation
    }
}
