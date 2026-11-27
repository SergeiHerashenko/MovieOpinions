using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Передає вхідні дані для входу за телефоном.
    ///
    /// (Carries the input for phone sign-in.)
    /// </summary>
    public sealed class SignInWithPhoneCommand : IRequest<Result<SignInResponse<Guid>>>
    {
        /// <summary>
        /// Міжнародний код країни, переданий для входу за телефоном.
        ///
        /// (The country calling code supplied for phone sign-in.)
        /// </summary>
        public string CountryCode { get; }

        /// <summary>
        /// Національна частина номера телефону без коду країни.
        ///
        /// (The national phone-number component without the country calling code.)
        /// </summary>
        public string PhoneNumber { get; }

        /// <summary>
        /// Пароль у відкритому вигляді, переданий для перевірки.
        ///
        /// (The plaintext password supplied for verification.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Зберігає введені складові номера телефону та пароль.
        ///
        /// (Stores the supplied phone-number components and password.)
        /// </summary>
        /// <param name="countryCode">
        /// Міжнародний код країни.
        ///
        /// (The country calling code.)
        /// </param>
        /// <param name="phoneNumber">
        /// Національна частина номера без міжнародного коду.
        ///
        /// (The national phone-number component without the calling code.)
        /// </param>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        public SignInWithPhoneCommand(
            string countryCode,
            string phoneNumber,
            string password)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
            Password = password;
        }
    }
}
