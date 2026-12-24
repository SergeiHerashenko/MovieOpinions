using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Визначає контракт читання запитів на відновлення пароля без блокування для запису.
    ///
    /// (Defines the password reset request read contract without acquiring a write lock.)
    /// </summary>
    public interface IUserPasswordResetReadRepository
    {
        /// <summary>
        /// Завантажує запит на відновлення пароля зі збереженим статусом Active за токеном сценарію.
        ///
        /// (Loads a password reset request with stored Active status by its flow token.)
        /// </summary>
        /// <param name="passwordResetFlowToken">
        /// Токен сценарію відновлення пароля.
        ///
        /// (The password reset flow token.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Знайдений запит зі статусом Active або null за відсутності відповідного запису.
        ///
        /// (The matching request with Active status, or null if no matching record exists.)
        /// </returns>
        /// <remarks>
        /// Фільтрація за статусом не враховує поточний час. Запит зі статусом Active і вичерпаним строком дії
        /// також завантажується. Чинність окремо перевіряється через IsActive.
        ///
        /// (Status filtering does not consider the current time. An elapsed request with Active status is also
        /// loaded. Activity is checked separately through IsActive.)
        /// </remarks>
        Task<UserPasswordReset?> GetActiveByFlowTokenAsync(
            PasswordResetFlowToken passwordResetFlowToken,
            CancellationToken cancellationToken = default);
    }
}
