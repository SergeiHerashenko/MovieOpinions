using Authorization.Application.Contracts.Common;
using Authorization.Application.Contracts.Notifications;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Orchestration
{
    internal sealed class ConfirmRegistrationContext
    {
        public UserId UserId { get; }

        public Login Login { get; }

        public Role Role { get; }

        public CommunicationChannel CommunicationChannel { get; }

        public NotificationType NotificationType { get; }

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

        public static ConfirmRegistrationContext Create(
            UserId userId,
            Login login,
            Role role,
            CommunicationChannel communicationChannel,
            NotificationType notificationType)
            => new(userId, login, role, communicationChannel, notificationType);
    }
}
