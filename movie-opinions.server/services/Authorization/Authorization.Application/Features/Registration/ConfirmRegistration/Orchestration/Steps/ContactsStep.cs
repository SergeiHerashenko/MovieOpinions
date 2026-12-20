using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration.Steps
{
    /// <summary>
    /// Реалізує крок створення контакту та його компенсацію для підтвердження реєстрації.
    ///
    /// (Implements the contact creation and compensation step for registration confirmation.)
    /// </summary>
    /// <param name="contactsSender">
    /// Порт операцій створення та видалення контакту.
    ///
    /// (The contact creation and deletion port.)
    /// </param>
    internal sealed class ContactsStep(IContactsSender contactsSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        /// <summary>
        /// Другий крок прямої оркестрації, після створення профілю.
        ///
        /// (The second forward orchestration step, after profile creation.)
        /// </summary>
        public int Order => 2;

        /// <summary>
        /// Створює контакт на основі ідентифікатора, логіна й каналу користувача.
        ///
        /// (Creates a contact from the user identifier, login, and channel.)
        /// </summary>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат виконання зовнішньої операції створення.
        ///
        /// (The external creation operation result.)
        /// </returns>
        public async Task<Result> ExecuteAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await contactsSender.SendCreateContactRequestAsync(
                CreateContactRequest.Create(context.UserId, context.Login, context.CommunicationChannel),
                cancellationToken
            );
        }

        /// <summary>
        /// Надсилає запит видалення контакту за тими самими даними користувача.
        ///
        /// (Submits a contact deletion request using the same user data.)
        /// </summary>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат спроби компенсації.
        ///
        /// (The compensation attempt result.)
        /// </returns>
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
