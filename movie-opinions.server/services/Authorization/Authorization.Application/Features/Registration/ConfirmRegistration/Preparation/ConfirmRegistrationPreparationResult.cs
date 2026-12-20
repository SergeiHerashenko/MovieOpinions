using Authorization.Application.Common.Security;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Preparation
{
    /// <summary>
    /// Об’єднує результати підготовки підтвердження реєстрації до транзакційних етапів.
    ///
    /// (Groups registration confirmation preparation results before the transactional stages.)
    /// </summary>
    internal sealed class ConfirmRegistrationPreparationResult
    {
        /// <summary>
        /// Завантажена незавершена реєстрація.
        ///
        /// (The loaded pending registration.)
        /// </summary>
        public UserPendingRegistration Pending { get; }

        /// <summary>
        /// Створений, ще не збережений агрегат користувача.
        ///
        /// (The created, not-yet-persisted user aggregate.)
        /// </summary>
        public User User { get; }

        /// <summary>
        /// Підготовлені токени користувацької сесії.
        ///
        /// (The prepared user-session tokens.)
        /// </summary>
        public TokenResponse TokenResponse { get; }

        /// <summary>
        /// Ініціалізує результат підготовки підтвердження.
        ///
        /// (Initializes the confirmation preparation result.)
        /// </summary>
        /// <param name="pending">
        /// Завантажений агрегат незавершеної реєстрації.
        ///
        /// (The loaded pending-registration aggregate.)
        /// </param>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="tokenResponse">
        /// Підготовлений результат створення сесії.
        ///
        /// (The prepared session-creation result.)
        /// </param>
        public ConfirmRegistrationPreparationResult(
            UserPendingRegistration pending,
            User user,
            TokenResponse tokenResponse)
        {
            Pending = pending;
            User = user;
            TokenResponse = tokenResponse;
        }
    }
}
