using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithPhone
{
    /// <summary>
    /// Представляє команду початку відновлення пароля за номером телефону.
    ///
    /// (Represents a command to initiate password reset by phone number.)
    /// </summary>
    public class RequestPasswordResetWithPhoneCommand : IRequest<Result<RequestPasswordResetResponse>>
    {
        /// <summary>
        /// Вхідний телефонний код країни.
        ///
        /// (The supplied phone country code.)
        /// </summary>
        public string CountryCode { get; }

        /// <summary>
        /// Вхідний національний номер телефону без коду країни.
        ///
        /// (The supplied national phone number excluding the country code.)
        /// </summary>
        public string PhoneNumber { get; }

        /// <summary>
        /// Ініціалізує команду початку відновлення пароля.
        ///
        /// (Initializes the password reset initiation command.)
        /// </summary>
        /// <param name="countryCode">
        /// Вхідний телефонний код країни.
        ///
        /// (The supplied phone country code.)
        /// </param>
        /// <param name="phoneNumber">
        /// Вхідний національний номер телефону без коду країни.
        ///
        /// (The supplied national phone number excluding the country code.)
        /// </param>
        public RequestPasswordResetWithPhoneCommand(string countryCode, string phoneNumber)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
        }
    }
}
