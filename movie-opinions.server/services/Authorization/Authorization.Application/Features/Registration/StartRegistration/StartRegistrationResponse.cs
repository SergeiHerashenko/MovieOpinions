using Authorization.Application.Features.Registration.StartRegistration.Enums;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    public class StartRegistrationResponse
    {
        public StartRegistrationNextStep NextStep { get; }

        public string RegistrationFlowToken { get; }

        private StartRegistrationResponse(StartRegistrationNextStep nextStep, string registrationFlowToken)
        {
            NextStep = nextStep;
            RegistrationFlowToken = registrationFlowToken;
        }

        public static StartRegistrationResponse Create(
            StartRegistrationNextStep nextStep,
            string registrationFlowToken)
            => new(nextStep, registrationFlowToken);
    }
}
