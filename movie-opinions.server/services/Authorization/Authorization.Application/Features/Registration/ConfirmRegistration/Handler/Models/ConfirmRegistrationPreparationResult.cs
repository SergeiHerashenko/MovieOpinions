using Authorization.Application.Common.Security;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Handler.Models
{
    /// <summary>
    /// Об’єднує дані, підготовлені до захоплення потоку підтвердження.
    ///
    /// (Groups data prepared before the confirmation flow is claimed.)
    /// </summary>
    public sealed class ConfirmRegistrationPreparationResult
    {
        /// <summary>
        /// Попередній знімок незавершеної реєстрації, використаний для підготовки.
        ///
        /// (The preliminary pending-registration snapshot used during preparation.)
        /// </summary>
        public UserPendingRegistration Pending { get; }

        /// <summary>
        /// Створений у пам’яті користувач, який ще потребує збереження.
        ///
        /// (The user created in memory and awaiting persistence.)
        /// </summary>
        public User User { get; }

        /// <summary>
        /// Підготовлений access-токен і доменний refresh-токен майбутньої сесії.
        ///
        /// (The prepared access token and domain refresh token for the new session.)
        /// </summary>
        public TokenResponse TokenResponse { get; }

        /// <summary>
        /// Об’єднує попередній знімок реєстрації, підготовленого користувача та дані сесії.
        ///
        /// (Groups the preliminary registration snapshot, prepared user, and session data.)
        /// </summary>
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
