using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Містить вхідні дані для початку реєстрації через email.
    ///
    /// (Contains the input for starting registration with an email address.)
    /// </summary>
    /// <remarks>
    /// Пароль і його підтвердження не призначені для збереження чи журналювання.
    ///
    /// (The password and its confirmation must not be persisted or logged.)
    /// </remarks>
    public class StartRegistrationWithEmailCommand : IRequest<Result<StartRegistrationResponse>>
    {
        /// <summary>
        /// Email-адреса в початковому вигляді, отримана від клієнта.
        ///
        /// (The email address in its original form received from the client.)
        /// </summary>
        public string Email { get; }

        /// <summary>
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Повторне введення пароля для перевірки збігу.
        ///
        /// (The repeated password used to check that both entries match.)
        /// </summary>
        public string ConfirmPassword { get; }

        /// <summary>
        /// Ознака прийняття умов реєстрації.
        ///
        /// (Indicates acceptance of the registration terms.)
        /// </summary>
        public bool AcceptTerms { get; }

        /// <summary>
        /// Зберігає email, пароль, його підтвердження та прийняття умов із вхідного запиту.
        ///
        /// (Stores the email, password, password confirmation, and terms acceptance from the input request.)
        /// </summary>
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
