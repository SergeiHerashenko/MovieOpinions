using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Передає спільні дані підготовленого користувача інтеграційним крокам реєстрації.
    ///
    /// (Carries shared prepared-user data for registration integration steps.)
    /// </summary>
    public sealed class ConfirmRegistrationContext
    {
        /// <summary>
        /// Доменний ідентифікатор підготовленого користувача.
        ///
        /// (The prepared user’s domain ID.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Доменний логін підготовленого користувача.
        ///
        /// (The prepared user’s domain login.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Роль підготовленого користувача.
        ///
        /// (The prepared user’s role.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Канал зв’язку, визначений за типом логіна.
        ///
        /// (The communication channel selected from the login type.)
        /// </summary>
        public CommunicationChannel CommunicationChannel { get; }

        /// <summary>
        /// Тип пов’язаного сповіщення, збережений у контексті реєстрації.
        ///
        /// (The associated notification type stored in the registration context.)
        /// </summary>
        public NotificationType NotificationType { get; }

        /// <summary>
        /// Зберігає підготовлені дані користувача, канал і тип пов’язаного сповіщення.
        ///
        /// (Stores prepared user data, the channel, and the associated notification type.)
        /// </summary>
        private ConfirmRegistrationContext(
            UserId userId,
            Login login,
            Role role,
            CommunicationChannel communicationChannel,
            NotificationType notificationType)
        {
            UserId = userId;
            Login = login;
            Role = role;
            CommunicationChannel = communicationChannel;
            NotificationType = notificationType;
        }

        /// <summary>
        /// Формує спільний контекст інтеграцій із підготовлених доменних даних.
        ///
        /// (Builds the shared integration context from prepared domain data.)
        /// </summary>
        public static ConfirmRegistrationContext Create(
            UserId userId,
            Login login,
            Role role,
            CommunicationChannel communicationChannel,
            NotificationType notificationType)
            => new(
                userId,
                login,
                role,
                communicationChannel,
                notificationType
            );
    }
}
