using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Profiles;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration.Steps
{
    internal sealed class ProfileStep(IProfileSender profileSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        public int Order => 1;

        public async Task<Result> ExecuteAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await profileSender.SendCreateProfileRequestAsync(
                CreateProfileRequest.Create(context.UserId, context.Login, context.Role),
                cancellationToken
            );
        }

        public async Task<Result> RollbackAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await profileSender.SendDeleteProfileRequestAsync(
                DeleteProfileRequest.Create(context.UserId, context.Login, context.Role),
                cancellationToken
            );
        }
    }
}
