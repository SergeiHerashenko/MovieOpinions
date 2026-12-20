using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    public class ResendRegistrationConfirmationCommand : IRequest<Result<ResendRegistrationConfirmationResponse>>
    {
        public string RegistrationFlowToken { get; }

        public ResendRegistrationConfirmationCommand(string registrationFlowToken)
        {
            RegistrationFlowToken = registrationFlowToken;
        }
    }
}
