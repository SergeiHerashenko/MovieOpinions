using Authorization.Application.Contracts.Common;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Contracts.Notifications
{
    /// <summary>
    /// Містить дані запиту до сервісу повідомлень.
    ///
    /// (Contains request data for the notification service.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора, наприклад Guid.
    ///
    /// (The scalar identifier value type, for example Guid.)
    /// </typeparam>
    public class NotificationRequest<TId>
    {
        /// <summary>
        /// Ідентифікатор об’єкта, з яким пов’язане повідомлення.
        ///
        /// (The identifier of the object associated with the notification.)
        /// </summary>
        public TId ReferenceId { get; }

        /// <summary>
        /// Адреса отримувача у вибраному каналі зв’язку.
        ///
        /// (The recipient address in the selected communication channel.)
        /// </summary>
        public string Recipient { get; }

        /// <summary>
        /// Тип повідомлення, за яким сервіс визначає сценарій обробки.
        ///
        /// (The notification type used by the service to select its processing flow.)
        /// </summary>
        public NotificationType NotificationType { get; }

        /// <summary>
        /// Канал надсилання повідомлення.
        ///
        /// (The notification delivery channel.)
        /// </summary>
        public CommunicationChannel Channel { get; }

        /// <summary>
        /// Зберігає дані запиту на сповіщення.
        ///
        /// (Stores the notification request data.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор об’єкта, з яким пов’язане сповіщення.
        ///
        /// (The identifier of the object associated with the notification.)
        /// </param>
        /// <param name="recipient">
        /// Адреса отримувача у вибраному каналі.
        ///
        /// (The recipient address in the selected channel.)
        /// </param>
        /// <param name="notificationType">
        /// Тип запиту на сповіщення.
        ///
        /// (The notification request type.)
        /// </param>
        /// <param name="channel">
        /// Канал передавання сповіщення.
        ///
        /// (The notification delivery channel.)
        /// </param>
        internal NotificationRequest(
            TId userId,
            string recipient,
            NotificationType notificationType,
            CommunicationChannel channel)
        {
            ReferenceId = userId;
            Recipient = recipient;
            NotificationType = notificationType;
            Channel = channel;
        }
    }

    /// <summary>
    /// Доповнює запит даними для формування вмісту повідомлення.
    ///
    /// (Extends the request with data used to build notification content.)
    /// </summary>
    public sealed class NotificationRequest<TId, TData> : NotificationRequest<TId>
    {
        /// <summary>
        /// Додаткові дані конкретного типу повідомлення.
        ///
        /// (Additional data for the specific notification type.)
        /// </summary>
        public TData Data { get; }

        /// <summary>
        /// Доповнює запит на сповіщення конкретними даними його вмісту.
        ///
        /// (Extends the notification request with its content-specific data.)
        /// </summary>
        /// <param name="referenceId">
        /// Ідентифікатор об’єкта, з яким пов’язане сповіщення.
        ///
        /// (The identifier of the object associated with the notification.)
        /// </param>
        /// <param name="recipient">
        /// Адреса отримувача у вибраному каналі.
        ///
        /// (The recipient address in the selected channel.)
        /// </param>
        /// <param name="notificationType">
        /// Тип запиту на сповіщення.
        ///
        /// (The notification request type.)
        /// </param>
        /// <param name="channel">
        /// Канал передавання сповіщення.
        ///
        /// (The notification delivery channel.)
        /// </param>
        /// <param name="data">
        /// Додаткові дані конкретного сповіщення.
        ///
        /// (The additional data for this notification.)
        /// </param>
        internal NotificationRequest(
            TId referenceId,
            string recipient,
            NotificationType notificationType,
            CommunicationChannel channel,
            TData data)
            : base(referenceId, recipient, notificationType, channel)
        {
            Data = data;
        }
    }

    /// <summary>
    /// Формує запити, переносячи скалярні значення з доменних об’єктів.
    ///
    /// (Builds requests by extracting scalar values from domain objects.)
    /// </summary>
    public static class NotificationRequest
    {
        /// <summary>
        /// Формує запит із доменного логіна отримувача.
        ///
        /// (Builds a request using the recipient’s domain login.)
        /// </summary>
        public static NotificationRequest<TId> Create<TId>(
            StronglyTypedId<TId> referenceId,
            Login recipient,
            NotificationType notificationType,
            CommunicationChannel channel)
        {
            return new NotificationRequest<TId>(
                referenceId.Value,
                recipient.Value,
                notificationType,
                channel
            );
        }

        /// <summary>
        /// Формує запит із рядкової адреси отримувача.
        ///
        /// (Builds a request using the recipient address as a string.)
        /// </summary>
        public static NotificationRequest<TId> Create<TId>(
            StronglyTypedId<TId> referenceId,
            string recipient,
            NotificationType notificationType,
            CommunicationChannel channel)
        {
            return new NotificationRequest<TId>(
                referenceId.Value,
                recipient,
                notificationType,
                channel
            );
        }

        /// <summary>
        /// Формує запит із доменного логіна та додаткових даних повідомлення.
        ///
        /// (Builds a request using the domain login and additional notification data.)
        /// </summary>
        public static NotificationRequest<TId, TData> Create<TId, TData>(
            StronglyTypedId<TId> referenceId,
            Login recipient,
            NotificationType notificationType,
            CommunicationChannel channel,
            TData data)
        {
            return new NotificationRequest<TId, TData>(
                referenceId.Value,
                recipient.Value,
                notificationType,
                channel,
                data
            );
        }
    }
}
