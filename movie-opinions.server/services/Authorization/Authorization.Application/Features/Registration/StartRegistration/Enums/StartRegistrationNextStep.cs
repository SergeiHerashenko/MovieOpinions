namespace Authorization.Application.Features.Registration.StartRegistration.Enums
{
    /// <summary>
    /// Визначає наступний крок після успішного початку реєстрації.
    ///
    /// (Defines the next step after successful registration start.)
    /// </summary>
    public enum StartRegistrationNextStep
    {
        /// <summary>
        /// Підтвердження володіння електронною поштою.
        ///
        /// (Email ownership confirmation.)
        /// </summary>
        EmailConfirmation,

        /// <summary>
        /// Підтвердження володіння номером телефону через SMS.
        ///
        /// (Phone number ownership confirmation via SMS.)
        /// </summary>
        SmsConfirmation
    }
}
