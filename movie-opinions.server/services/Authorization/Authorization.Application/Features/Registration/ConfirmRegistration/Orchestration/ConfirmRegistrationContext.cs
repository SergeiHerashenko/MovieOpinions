using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration
{
    /// <summary>
    /// Містить спільні дані виконання та компенсації інтеграцій підтвердження реєстрації.
    ///
    /// (Contains shared execution and compensation data for registration confirmation integrations.)
    /// </summary>
    internal sealed class ConfirmRegistrationContext
    {
        /// <summary>
        /// Ідентифікатор підготовленого користувача, спільний для зовнішніх кроків.
        ///
        /// (The prepared user identifier shared by external steps.)
        /// </summary>
        public UserId UserId { get; }

        /// <summary>
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </summary>
        public Login Login { get; }

        /// <summary>
        /// Роль підготовленого користувача.
        ///
        /// (The prepared user role.)
        /// </summary>
        public Role Role { get; }

        /// <summary>
        /// Канал контактних даних, похідний від типу логіна.
        ///
        /// (The contact channel derived from the login type.)
        /// </summary>
        public CommunicationChannel CommunicationChannel { get; }

        /// <summary>
        /// Призначення сповіщення, збережене для контексту сценарію.
        ///
        /// (The notification purpose retained in the workflow context.)
        /// </summary>
        public NotificationType NotificationType { get; }

        /// <summary>
        /// Ініціалізує контекст інтеграцій підтвердження.
        ///
        /// (Initializes the confirmation integration context.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        /// <param name="communicationChannel">
        /// Канал комунікації.
        ///
        /// (The communication channel.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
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
        /// Створює контекст зовнішніх кроків та їх компенсації.
        ///
        /// (Creates the context for external steps and their compensation.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="role">
        /// Роль користувача.
        ///
        /// (The user role.)
        /// </param>
        /// <param name="communicationChannel">
        /// Канал комунікації.
        ///
        /// (The communication channel.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <returns>
        /// Створений екземпляр.
        ///
        /// (The created instance.)
        /// </returns>
        public static ConfirmRegistrationContext Create(
            UserId userId,
            Login login,
            Role role,
            CommunicationChannel communicationChannel,
            NotificationType notificationType)
            => new(userId, login, role, communicationChannel, notificationType);
    }
}
