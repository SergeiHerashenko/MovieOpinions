using Authorization.Application.Contracts.Common;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Contracts.Notifications
{
    /// <summary>
    /// Представляє інтеграційний запит на створення сповіщення без додаткових даних.
    ///
    /// (Represents an integration request to create a notification without additional data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип ідентифікатора пов’язаного запису.
    ///
    /// (The associated record identifier type.)
    /// </typeparam>
    public class NotificationRequest<TId>
    {
        /// <summary>
        /// Ідентифікатор запису, з яким пов’язане сповіщення.
        ///
        /// (The identifier of the record associated with the notification.)
        /// </summary>
        public TId ReferenceId { get; }

        /// <summary>
        /// Текстова адреса отримувача сповіщення.
        ///
        /// (The textual notification recipient address.)
        /// </summary>
        public string Recipient { get; }

        /// <summary>
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </summary>
        public NotificationType NotificationType { get; }

        /// <summary>
        /// Канал надсилання сповіщення.
        ///
        /// (The notification delivery channel.)
        /// </summary>
        public CommunicationChannel Channel { get; }

        /// <summary>
        /// Ініціалізує базовий контракт сповіщення.
        ///
        /// (Initializes the base notification contract.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор пов’язаного запису, не обов’язково користувача.
        ///
        /// (The associated record identifier, not necessarily a user identifier.)
        /// </param>
        /// <param name="recipient">
        /// Текстова адреса отримувача.
        ///
        /// (The textual recipient address.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <param name="channel">
        /// Канал надсилання.
        ///
        /// (The delivery channel.)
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
    /// Розширює базовий запит сповіщення типізованими додатковими даними.
    ///
    /// (Extends the base notification request with typed additional data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип ідентифікатора пов’язаного запису.
    ///
    /// (The associated record identifier type.)
    /// </typeparam>
    /// <typeparam name="TData">
    /// Тип додаткових даних сповіщення.
    ///
    /// (The additional notification payload type.)
    /// </typeparam>
    public sealed class NotificationRequest<TId, TData> : NotificationRequest<TId>
    {
        /// <summary>
        /// Додаткові дані для формування сповіщення.
        ///
        /// (The additional data used to build the notification.)
        /// </summary>
        public TData Data { get; }

        /// <summary>
        /// Ініціалізує контракт сповіщення з додатковими даними.
        ///
        /// (Initializes a notification contract with additional data.)
        /// </summary>
        /// <param name="referenceId">
        /// Ідентифікатор пов’язаного запису.
        ///
        /// (The associated record identifier.)
        /// </param>
        /// <param name="recipient">
        /// Текстова адреса отримувача.
        ///
        /// (The textual recipient address.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <param name="channel">
        /// Канал надсилання.
        ///
        /// (The delivery channel.)
        /// </param>
        /// <param name="data">
        /// Додаткові дані сповіщення.
        ///
        /// (The additional notification payload.)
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
    /// Надає фабрики створення інтеграційних контрактів сповіщень із доменних значень.
    ///
    /// (Provides factories for creating notification integration contracts from domain values.)
    /// </summary>
    public static class NotificationRequest
    {
        /// <summary>
        /// Створює запит сповіщення, перетворюючи доменний ідентифікатор на його значення.
        ///
        /// (Creates a notification request by extracting the domain identifier value.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier type.)
        /// </typeparam>
        /// <param name="referenceId">
        /// Строго типізований доменний ідентифікатор.
        ///
        /// (The strongly typed domain identifier.)
        /// </param>
        /// <param name="recipient">
        /// Доменний логін отримувача.
        ///
        /// (The recipient domain login.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <param name="channel">
        /// Канал надсилання.
        ///
        /// (The delivery channel.)
        /// </param>
        /// <returns>
        /// Створений інтеграційний запит сповіщення.
        ///
        /// (The created notification integration request.)
        /// </returns>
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
        /// Створює запит сповіщення, перетворюючи доменний ідентифікатор на його значення.
        ///
        /// (Creates a notification request by extracting the domain identifier value.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier type.)
        /// </typeparam>
        /// <param name="referenceId">
        /// Строго типізований доменний ідентифікатор.
        ///
        /// (The strongly typed domain identifier.)
        /// </param>
        /// <param name="recipient">
        /// Текстова адреса отримувача.
        ///
        /// (The textual recipient address.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <param name="channel">
        /// Канал надсилання.
        ///
        /// (The delivery channel.)
        /// </param>
        /// <returns>
        /// Створений інтеграційний запит сповіщення.
        ///
        /// (The created notification integration request.)
        /// </returns>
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
        /// Створює запит сповіщення, перетворюючи доменний ідентифікатор на його значення та зберігаючи додаткові дані.
        ///
        /// (Creates a notification request by extracting the domain identifier value and carrying the additional
        /// payload.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип ідентифікатора пов’язаного запису.
        ///
        /// (The associated record identifier type.)
        /// </typeparam>
        /// <typeparam name="TData">
        /// Тип додаткових даних сповіщення.
        ///
        /// (The additional notification payload type.)
        /// </typeparam>
        /// <param name="referenceId">
        /// Строго типізований доменний ідентифікатор.
        ///
        /// (The strongly typed domain identifier.)
        /// </param>
        /// <param name="recipient">
        /// Доменний логін отримувача.
        ///
        /// (The recipient domain login.)
        /// </param>
        /// <param name="notificationType">
        /// Призначення сповіщення.
        ///
        /// (The notification purpose.)
        /// </param>
        /// <param name="channel">
        /// Канал надсилання.
        ///
        /// (The delivery channel.)
        /// </param>
        /// <param name="data">
        /// Додаткові дані сповіщення.
        ///
        /// (The additional notification payload.)
        /// </param>
        /// <returns>
        /// Створений інтеграційний запит сповіщення.
        ///
        /// (The created notification integration request.)
        /// </returns>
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
