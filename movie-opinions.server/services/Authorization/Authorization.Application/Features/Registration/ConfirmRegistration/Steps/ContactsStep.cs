using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Steps
{
    /// <summary>
    /// Створює контакт користувача в зовнішньому сервісі та надає компенсацію його створення.
    ///
    /// (Creates a user contact in the external service and provides compensation for its creation.)
    /// </summary>
    public sealed class ContactsStep(IContactsSender contactsSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        /// <summary>
        /// Порядок кроку створення контакту після кроку профілю.
        ///
        /// (The contact creation step’s order after the profile step.)
        /// </summary>
        public int Order => 2;

        /// <summary>
        /// Передає запит на створення контакту за логіном і каналом зв’язку користувача.
        ///
        /// (Submits a contact creation request using the user login and communication channel.)
        /// </summary>
        public async Task<Result> ExecuteAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await contactsSender.SendCreateContactRequestAsync(
                CreateContactRequest.Create(
                    context.UserId,
                    context.Login,
                    context.CommunicationChannel
                ),
                cancellationToken
            );
        }

        /// <summary>
        /// Компенсує створення контакту через запит видалення цього контакту.
        ///
        /// (Compensates contact creation by requesting deletion of that contact.)
        /// </summary>
        public async Task<Result> RollbackAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await contactsSender.SendDeleteContactRequestAsync(
                DeleteContactRequest.Create(
                    context.UserId,
                    context.Login,
                    context.CommunicationChannel
                ),
                cancellationToken
            );
        }
    }
}
