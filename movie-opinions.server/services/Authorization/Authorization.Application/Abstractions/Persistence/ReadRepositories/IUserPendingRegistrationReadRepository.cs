using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Визначає контракт читання незавершених реєстрацій без транзакційного запису.
    ///
    /// (Defines pending-registration reads outside transactional writes.)
    /// </summary>
    public interface IUserPendingRegistrationReadRepository
    {
        /// <summary>
        /// Завантажує реєстрацію зі статусом Active за токеном сценарію.
        ///
        /// (Loads an Active registration by its flow token.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Токен незавершеної реєстрації.
        ///
        /// (The pending-registration flow token.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Активний за статусом агрегат або null, якщо запис не знайдено.
        ///
        /// (The aggregate with Active status, or null if none is found.)
        /// </returns>
        /// <remarks>
        /// Фільтрація за статусом не замінює перевірку строку дії.
        /// Прикладний сценарій окремо перевіряє IsExpired.
        ///
        /// (Status filtering does not replace expiration checking.
        /// The application workflow checks IsExpired separately.)
        /// </remarks>
        Task<UserPendingRegistration?> GetActiveByFlowTokenAsync(
            RegistrationFlowToken registrationFlowToken,
            CancellationToken cancellationToken = default);
    }
}
