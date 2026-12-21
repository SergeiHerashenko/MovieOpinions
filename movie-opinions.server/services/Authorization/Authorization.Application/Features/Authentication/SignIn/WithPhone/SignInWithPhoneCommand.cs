using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    public sealed class SignInWithPhoneCommand : IRequest<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        public string CountryCode { get; }

        public string PhoneNumber { get; }

        public string Password { get; }

        public SignInWithPhoneCommand(string countryCode, string phoneNumber, string password)
        {
            CountryCode = countryCode;
            PhoneNumber = phoneNumber;
            Password = password;
        }
    }
}
