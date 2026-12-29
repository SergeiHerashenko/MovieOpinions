using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт завантаження запитів на відновлення пароля з блокуванням та збереження змін
    /// агрегату.
    ///
    /// (Defines the contract for loading password reset requests with a write lock and persisting aggregate
    /// changes.)
    /// </summary>
    /// <remarks>
    /// Операції виконуються в межах транзакції викликача без окремого підтвердження транзакції.
    ///
    /// (Operations execute within the caller's transaction without a separate commit.)
    /// </remarks>
    public interface IUserPasswordResetWriteRepository
    {
        /// <summary>
        /// Завантажує запит зі збереженим статусом Active за ідентифікатором із блокуванням для запису.
        ///
        /// (Loads a password reset request with stored Active status by identifier while acquiring a write
        /// lock.)
        /// </summary>
        /// <remarks>
        /// Блокування діє до завершення транзакції викликача. Фільтрація за статусом не враховує строк дії:
        /// запит, строк якого сплив, також може бути завантажений. Його актуальність перевіряється окремо
        /// через IsActive або під час виконання відповідної доменної операції.
        ///
        /// (The lock remains in effect until the caller's transaction ends. Status filtering does not consider
        /// the deadline: an elapsed request may also be loaded. Its activity is checked separately through
        /// IsActive or during the corresponding domain operation.)
        /// </remarks>
        /// <param name="userPasswordResetId">
        /// Типізований ідентифікатор запиту.
        ///
        /// (The strongly typed request identifier.)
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
        Task<UserPasswordReset?> GetActiveByIdForUpdateAsync(
            UserPasswordResetId userPasswordResetId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає новостворений запит на відновлення пароля.
        ///
        /// (Persists a newly created password reset request.)
        /// </summary>
        /// <param name="entity">
        /// Створена доменна сутність відновлення пароля.
        ///
        /// (The created password reset domain entity.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        Task CreateAsync(UserPasswordReset entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Застосовує записану зміну стану запиту на відновлення пароля.
        ///
        /// (Applies the recorded change to a password reset request.)
        /// </summary>
        /// <param name="entity">
        /// Зміна агрегату, що містить оновлений запит.
        ///
        /// (The aggregate change containing the updated request.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        Task UpdateAsync(UserPasswordResetUpdated entity, CancellationToken cancellationToken = default);
    }
}
