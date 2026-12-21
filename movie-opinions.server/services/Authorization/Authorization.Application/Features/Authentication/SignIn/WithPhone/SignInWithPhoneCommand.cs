using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Запит входу користувача за номером телефону.
    ///
    /// (User sign-in request using a phone number.)
    /// </summary>
    public sealed class SignInWithPhoneCommand : IRequest<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        /// <summary>
        /// Телефонний код країни.
        ///
        /// (The phone country calling code.)
        /// </summary>
        public string CountryCode { get; }

        /// <summary>
        /// Національна частина номера телефону.
        ///
        /// (The national phone number.)
        /// </summary>
        public string PhoneNumber { get; }

        /// <summary>
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// Зберігає номер телефону та пароль спроби входу.
        ///
        /// (Stores the phone number and sign-in attempt password.)
        /// </summary>
        /// <param name="countryCode">
        /// Телефонний код країни.
        ///
        /// (The phone country calling code.)
        /// </param>
        /// <param name="phoneNumber">
        /// Національна частина номера телефону.
        ///
        /// (The national phone number.)
        /// </param>
        /// <param name="password">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        public SignInWithPhoneCommand(string countryCode, string phoneNumber, string password)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
            Password = password;
        }
    }
}
