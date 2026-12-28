using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;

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
        /// Завантажує запит на відновлення пароля зі збереженим статусом Active за його ідентифікатором.
        ///
        /// (Loads a password reset request with stored Active status by its identifier.)
        /// </summary>
        /// <remarks>
        /// Фільтрація виконується за збереженим статусом, без перевірки строку дії. Запит зі статусом Active
        /// після завершення строку дії також може бути завантажений; його чинність перевіряється через IsActive
        /// окремо.
        ///
        /// (Filtering uses the stored status without checking the deadline. An elapsed request with Active
        /// status may also be loaded; its activity is checked separately through IsActive.)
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
        Task<UserPasswordReset?> GetActiveByIdAsync(
            UserPasswordResetId userPasswordResetId,
            CancellationToken cancellationToken = default);
    }
}
