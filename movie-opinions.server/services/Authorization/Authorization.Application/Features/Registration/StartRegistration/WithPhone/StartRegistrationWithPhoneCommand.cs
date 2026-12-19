using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Представляє команду початку реєстрації через номер телефону.
    ///
    /// (Represents the command to start registration using phone number.)
    /// </summary>
    /// <remarks>
    /// Містить сирі вхідні значення для прикладної валідації; пароль та його підтвердження не слід журналювати.
    ///
    /// (Contains raw input values for application validation; the password and its confirmation must not be logged.)
    /// </remarks>
    public class StartRegistrationWithPhoneCommand : IRequest<Result<StartRegistrationResponse>>
    {
        /// <summary>
        /// Введений код країни номера телефону.
        ///
        /// (The supplied phone country code.)
        /// </summary>
        public string CountryCode { get; }

        /// <summary>
        /// Введена національна частина номера телефону.
        ///
        /// (The supplied national phone number.)
        /// </summary>
        public string PhoneNumber { get; }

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
        /// <param name="countryCode">
        /// Введений код країни.
        ///
        /// (The supplied country code.)
        /// </param>
        /// <param name="phoneNumber">
        /// Введена національна частина номера.
        ///
        /// (The supplied national phone number.)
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
