using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Abstractions.Persistence.ReadRepositories
{
    /// <summary>
    /// Надає читання незавершених реєстрацій без блокування для зміни.
    ///
    /// (Provides read access to pending registrations without acquiring a modification lock.)
    /// </summary>
    public interface IUserPendingRegistrationReadRepository
    {
        /// <summary>
        /// Знаходить незавершену реєстрацію за поточним токеном потоку.
        ///
        /// (Finds a pending registration by its current flow token.)
        /// </summary>
        /// <remarks>
        /// Строк дії та допустимість подальшої дії перевіряються окремо.
        ///
        /// (Expiration and eligibility for the next action are checked separately.)
        /// </remarks>
        /// <returns>
        /// Знайдена реєстрація або null, якщо токен не відповідає жодному запису.
        ///
        /// (The matching registration, or null when the token matches no record.)
        /// </returns>
        Task<UserPendingRegistration?> GetByFlowTokenAsync(
            RegistrationFlowToken registrationFlowToken,
            CancellationToken cancellationToken = default);
    }
}
