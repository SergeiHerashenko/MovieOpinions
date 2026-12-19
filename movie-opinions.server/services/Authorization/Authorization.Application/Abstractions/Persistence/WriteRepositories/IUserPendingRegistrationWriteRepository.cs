using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.AggregateChanges;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає транзакційний доступ до записів незавершеної реєстрації.
    ///
    /// (Defines transactional access to pending-registration records.)
    /// </summary>
    /// <remarks>
    /// Завантаження для оновлення, збереження й видалення виконуються в межах транзакції викликача.
    ///
    /// (Loading for update, persistence, and deletion operate within the caller’s transaction.)
    /// </remarks>
    public interface IUserPendingRegistrationWriteRepository
    {
        /// <summary>
        /// Завантажує незавершену реєстрацію за логіном із блокуванням існуючого запису для оновлення.
        ///
        /// (Loads a pending registration by login, locking the existing record for update.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Відновлений агрегат або null, якщо запис відсутній.
        ///
        /// (The restored aggregate or null when no record exists.)
        /// </returns>
        Task<UserPendingRegistration?> GetByLoginForUpdateAsync(
            Login login,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Завантажує незавершену реєстрацію за токеном потоку з блокуванням існуючого запису.
        ///
        /// (Loads a pending registration by flow token, locking the existing record.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Токен потоку реєстрації.
        ///
        /// (The registration flow token.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Відновлений агрегат або null, якщо запис відсутній.
        ///
        /// (The restored aggregate or null when no record exists.)
        /// </returns>
        Task<UserPendingRegistration?> GetByTokenForUpdateAsync(
           RegistrationFlowToken registrationFlowToken,
           CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає новий агрегат незавершеної реєстрації.
        ///
        /// (Persists a new pending-registration aggregate.)
        /// </summary>
        /// <param name="entity">
        /// Агрегат для створення запису.
        ///
        /// (The aggregate to persist as a new record.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання створення запису.
        ///
        /// (The record creation task.)
        /// </returns>
        Task CreateAsync(UserPendingRegistration entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Оновлює запис за ідентифікатором і знімком змінюваних полів доменної зміни.
        ///
        /// (Updates the record using the identifier and mutable-field snapshot carried by the domain change.)
        /// </summary>
        /// <param name="entity">
        /// Доменна зміна з полями для збереження.
        ///
        /// (The domain change carrying the fields to persist.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання оновлення запису.
        ///
        /// (The record update task.)
        /// </returns>
        Task UpdateAsync(UserPendingRegistrationUpdated entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Видаляє запис незавершеної реєстрації за ідентифікатором.
        ///
        /// (Deletes a pending-registration record by its identifier.)
        /// </summary>
        /// <param name="id">
        /// Ідентифікатор запису для видалення.
        ///
        /// (The identifier of the record to delete.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання видалення запису.
        ///
        /// (The record deletion task.)
        /// </returns>
        Task DeleteAsync(UserPendingRegistrationId id, CancellationToken cancellationToken = default);
    }
}
