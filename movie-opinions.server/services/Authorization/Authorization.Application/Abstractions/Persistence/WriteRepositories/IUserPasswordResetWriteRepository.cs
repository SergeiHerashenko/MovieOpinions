using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Визначає контракт запису сутностей відновлення пароля за змінами агрегату.
    ///
    /// (Defines the password reset entity write contract driven by aggregate changes.)
    /// </summary>
    /// <remarks>
    /// Операції виконуються в межах транзакції викликача без окремого підтвердження транзакції.
    ///
    /// (Operations execute within the caller's transaction without a separate commit.)
    /// </remarks>
    public interface IUserPasswordResetWriteRepository
    {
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
