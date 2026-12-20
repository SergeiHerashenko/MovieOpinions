using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration.Steps
{
    internal sealed class ContactsStep(IContactsSender contactsSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        public int Order => 2;

        public async Task<Result> ExecuteAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await contactsSender.SendCreateContactRequestAsync(
                CreateContactRequest.Create(context.UserId, context.Login, context.CommunicationChannel),
                cancellationToken
            );
        }

        public async Task<Result> RollbackAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await contactsSender.SendDeleteContactRequestAsync(
                DeleteContactRequest.Create(context.UserId, context.Login, context.CommunicationChannel),
                cancellationToken
            );
        }
    }
}
