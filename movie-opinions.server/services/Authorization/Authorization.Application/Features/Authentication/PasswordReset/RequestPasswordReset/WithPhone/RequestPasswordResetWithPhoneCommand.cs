using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithPhone
{
    public class RequestPasswordResetWithPhoneCommand : IRequest<Result<RequestPasswordResetResponse>>
    {
        public string CountryCode { get; }

        public string PhoneNumber { get; }

        public RequestPasswordResetWithPhoneCommand(string countryCode, string phoneNumber)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
        }
    }
}
