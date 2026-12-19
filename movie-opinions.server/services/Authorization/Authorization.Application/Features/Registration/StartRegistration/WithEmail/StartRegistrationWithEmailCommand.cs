using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Представляє команду початку реєстрації через електронну пошту.
    ///
    /// (Represents the command to start registration using email.)
    /// </summary>
    /// <remarks>
    /// Містить сирі вхідні значення для прикладної валідації; пароль та його підтвердження не слід журналювати.
    ///
    /// (Contains raw input values for application validation; the password and its confirmation must not be logged.)
    /// </remarks>
    public class StartRegistrationWithEmailCommand : IRequest<Result<StartRegistrationResponse>>
    {
        /// <summary>
        /// Введена адреса електронної пошти.
        ///
        /// (The supplied email address.)
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Підтвердження нового пароля.
        ///
        /// (The new-password confirmation.)
        /// </summary>
        public string ConfirmPassword { get; }

        /// <summary>
        /// Ознака прийняття умов реєстрації.
        ///
        /// (Indicates acceptance of the registration terms.)
        /// </summary>
        public bool AcceptTerms { get; }

        /// <summary>
        /// Ініціалізує команду переданими вхідними значеннями без доменної валідації.
        ///
        /// (Initializes the command with the supplied input values without domain validation.)
        /// </summary>
        /// <param name="email">
        /// Введена адреса електронної пошти.
        ///
        /// (The supplied email address.)
        /// </param>
        /// <param name="password">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <param name="confirmPassword">
        /// Повторно введений пароль.
        ///
        /// (The repeated password.)
        /// </param>
        /// <param name="acceptTerms">
        /// Ознака згоди з умовами реєстрації.
        ///
        /// (The registration-terms acceptance flag.)
        /// </param>
        public StartRegistrationWithEmailCommand(
            string email,
            string password,
            string confirmPassword,
            bool acceptTerms)
        {
            Email = email;
            Password = password;
            ConfirmPassword = confirmPassword;
            AcceptTerms = acceptTerms;
        }
    }
}
