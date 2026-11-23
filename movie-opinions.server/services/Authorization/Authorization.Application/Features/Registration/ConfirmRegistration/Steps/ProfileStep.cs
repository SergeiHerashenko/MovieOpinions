using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Contracts.Profiles;
using Authorization.Domain.Results;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Steps
{
    /// <summary>
    /// Створює профіль у зовнішньому сервісі та надає компенсацію його створення.
    ///
    /// (Creates a profile in the external service and provides compensation for its creation.)
    /// </summary>
    public sealed class ProfileStep(IProfileSender profileSender) : IOrchestratorStep<ConfirmRegistrationContext>
    {
        /// <summary>
        /// Порядок кроку створення профілю в інтеграціях реєстрації.
        ///
        /// (The profile creation step’s order within registration integrations.)
        /// </summary>
        public int Order => 1;

        /// <summary>
        /// Передає запит на створення профілю з ID, логіном і роллю користувача.
        ///
        /// (Submits a profile creation request containing the user ID, login, and role.)
        /// </summary>
        public async Task<Result> ExecuteAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await profileSender.SendCreateProfileRequestAsync(
                CreateProfileRequest.Create(
                    context.UserId,
                    context.Login,
                    context.Role
                ),
                cancellationToken
            );
        }

        /// <summary>
        /// Компенсує створення профілю через звичайний запит його видалення.
        ///
        /// (Compensates profile creation through the regular profile deletion request.)
        /// </summary>
        public async Task<Result> RollbackAsync(
            ConfirmRegistrationContext context,
            CancellationToken cancellationToken = default)
        {
            return await profileSender.SendDeleteProfileRequestAsync(
                DeleteProfileRequest.Create(
                    context.UserId,
                    context.Login,
                    context.Role
                ),
                cancellationToken
            );
        }
    }
}
