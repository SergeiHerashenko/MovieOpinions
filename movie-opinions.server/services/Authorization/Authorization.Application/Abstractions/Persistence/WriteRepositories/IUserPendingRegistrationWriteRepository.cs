using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Завантажує для зміни та зберігає незавершені реєстрації.
    ///
    /// (Loads pending registrations for modification and persists them.)
    /// </summary>
    public interface IUserPendingRegistrationWriteRepository
    {
        /// <summary>
        /// Завантажує незавершену реєстрацію з блокуванням для зміни.
        ///
        /// (Loads a pending registration with a lock for modification.)
        /// </summary>
        /// <returns>
        /// Знайдена реєстрація або null, якщо запис відсутній.
        ///
        /// (The matching registration, or null when no record exists.)
        /// </returns>
        /// <remarks>
        /// Викликається в активній транзакції UnitOfWork. Блокування знайденого запису діє до завершення транзакції.
        ///
        /// (Must run within an active UnitOfWork transaction. A matching record stays locked until the transaction
        /// ends.)
        /// </remarks>
        Task<UserPendingRegistration?> GetByLoginForUpdateAsync(
            Login login,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує реєстрацію за поточним flow token із блокуванням для зміни.
        ///
        /// (Loads a registration by its current flow token with a modification lock.)
        /// </summary>
        /// <remarks>
        /// Викликається в активній транзакції UnitOfWork. Статусом Active пошук не обмежується: поточний статус і
        /// строк дії перевіряє домен.
        ///
        /// (Must run within an active UnitOfWork transaction. The lookup is not restricted to Active: the domain
        /// checks the current status and expiration.)
        /// </remarks>
        /// <returns>
        /// Знайдена реєстрація або null; блокування знайденого запису діє до завершення транзакції.
        ///
        /// (The matching registration or null; a matching record remains locked until the transaction ends.)
        /// </returns>
        Task<UserPendingRegistration?> GetByTokenForUpdateAsync(
            RegistrationFlowToken registrationFlowToken,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає нову незавершену реєстрацію в поточній транзакції.
        ///
        /// (Persists a new pending registration in the current transaction.)
        /// </summary>
        Task CreateAsync(
            UserPendingRegistration entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає зміни наявної незавершеної реєстрації в поточній транзакції.
        ///
        /// (Persists changes to an existing pending registration in the current transaction.)
        /// </summary>
        Task UpdateAsync(
            UserPendingRegistration entity,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Видаляє незавершену реєстрацію за ідентифікатором у поточній транзакції.
        ///
        /// (Deletes a pending registration by ID in the current transaction.)
        /// </summary>
        Task DeleteAsync(
            UserPendingRegistrationId id,
            CancellationToken cancellationToken = default);
    }
}
