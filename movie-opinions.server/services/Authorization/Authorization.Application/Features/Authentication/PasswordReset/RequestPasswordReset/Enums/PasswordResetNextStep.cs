namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums
{
    /// <summary>
    /// Визначає наступний крок клієнта після початку відновлення пароля.
    ///
    /// (Defines the client's next step after password reset initiation.)
    /// </summary>
    public enum PasswordResetNextStep
    {
        /// <summary>
        /// Перехід до введення коду підтвердження для номера телефону.
        ///
        /// (Proceed to enter the confirmation code for the phone number.)
        /// </summary>
        Phone = 0,

        /// <summary>
        /// Перехід до перевірки електронної пошти для підтвердження запиту.
        ///
        /// (Proceed to check email for request confirmation.)
        /// </summary>
        Email = 1
    }
}
