using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    public class ConfirmRegistrationCommand : IRequest<Result<ConfirmRegistrationResponse<Guid>>>
    {
        public string RegistrationToken { get; }

        public string VerificationValue { get; }

        public ConfirmRegistrationCommand(string registrationToken, string verificationValue)
        {
            RegistrationToken = registrationToken;
            VerificationValue = verificationValue;
        }
    }
}
