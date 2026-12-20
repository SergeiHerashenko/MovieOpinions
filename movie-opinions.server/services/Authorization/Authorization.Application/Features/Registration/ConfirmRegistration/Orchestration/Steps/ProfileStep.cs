using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Profiles;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration.Steps
{
    /// <summary>
    /// Реалізує крок створення профілю та його компенсацію для підтвердження реєстрації.
    ///
    /// (Implements the profile creation and compensation step for registration confirmation.)
    /// </summary>
    /// <param name="profileSender">
    /// Порт операцій створення та видалення профілю.
    ///
    /// (The profile creation and deletion port.)
    /// </param>
    internal sealed class ProfileStep(IProfileSender profileSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        /// <summary>
        /// Перший крок прямої оркестрації підтвердження реєстрації.
        ///
        /// (The first forward registration confirmation orchestration step.)
        /// </summary>
        public int Order => 1;

        /// <summary>
        /// Створює профіль на основі ідентифікатора, логіна та ролі користувача.
        ///
        /// (Creates a profile from the user identifier, login, and role.)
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
            return await profileSender.SendCreateProfileRequestAsync(
                CreateProfileRequest.Create(context.UserId, context.Login, context.Role),
                cancellationToken
            );
        }

        /// <summary>
        /// Надсилає запит видалення профілю того самого користувача.
        ///
        /// (Submits a profile deletion request for the same user.)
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
            return await profileSender.SendDeleteProfileRequestAsync(
                DeleteProfileRequest.Create(context.UserId, context.Login, context.Role),
                cancellationToken
            );
        }
    }
}
