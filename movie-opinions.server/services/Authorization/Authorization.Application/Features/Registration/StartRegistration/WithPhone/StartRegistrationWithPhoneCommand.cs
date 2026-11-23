using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Містить вхідні дані для початку реєстрації через телефон.
    ///
    /// (Contains the input for starting registration with a phone number.)
    /// </summary>
    /// <remarks>
    /// Пароль і його підтвердження не призначені для збереження чи журналювання.
    ///
    /// (The password and its confirmation must not be persisted or logged.)
    /// </remarks>
    public class StartRegistrationWithPhoneCommand : IRequest<Result<StartRegistrationResponse>>
    {
        /// <summary>
        /// Міжнародний телефонний код країни, наприклад +380.
        ///
        /// (The international country calling code, for example +380.)
        /// </summary>
        public string CountryCode { get; }

        /// <summary>
        /// Національна частина телефонного номера без коду країни.
        ///
        /// (The national part of the phone number without the country calling code.)
        /// </summary>
        public string PhoneNumber { get; }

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
        /// Зберігає складові номера, пароль, його підтвердження та прийняття умов із запиту.
        ///
        /// (Stores the phone components, password, password confirmation, and terms acceptance from the request.)
        /// </summary>
        public StartRegistrationWithPhoneCommand(
            string countryCode,
            string phoneNumber,
            string password,
            string confirmPassword,
            bool acceptTerms)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
            Password = password;
            ConfirmPassword = confirmPassword;
            AcceptTerms = acceptTerms;
        }
    }
}
