using Authorization.Application.Contracts.Common;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Contracts.Contacts
{
    /// <summary>
    /// Містить дані запиту на видалення контакту користувача.
    ///
    /// (Contains the user contact видалення request data.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип значення ідентифікатора.
    ///
    /// (The identifier value type.)
    /// </typeparam>
    public sealed class DeleteContactRequest<TId>
    {
        /// <summary>
        /// Значення ідентифікатора користувача в інтеграційному контракті.
        ///
        /// (The user identifier value in the integration contract.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Значення логіна для контакту.
        ///
        /// (The login value for the contact.)
        /// </summary>
        public string ContactValue { get; }

        /// <summary>
        /// Канал контактних даних.
        ///
        /// (The contact communication channel.)
        /// </summary>
        public CommunicationChannel Channel { get; }

        /// <summary>
        /// Ініціалізує контракт видалення контакту.
        ///
        /// (Initializes the contact видалення contract.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="contactValue">
        /// Значення контактних даних.
        ///
        /// (The contact value.)
        /// </param>
        /// <param name="communicationChannel">
        /// Канал комунікації.
        ///
        /// (The communication channel.)
        /// </param>
        internal DeleteContactRequest(TId userId, string contactValue, CommunicationChannel communicationChannel)
        {
            UserId = userId;
            ContactValue = contactValue;
            Channel = communicationChannel;
        }
    }

    /// <summary>
    /// Містить фабрику запиту на видалення контакту з доменних значень.
    ///
    /// (Contains the factory for a contact видалення request from domain values.)
    /// </summary>
    public static class DeleteContactRequest
    {
        /// <summary>
        /// Створює контракт видалення контакту, витягуючи значення доменних ідентифікатора та логіна.
        ///
        /// (Creates the contact видалення contract by extracting the domain identifier and login values.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор агрегату.
        ///
        /// (The strongly typed aggregate identifier.)
        /// </param>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="channel">
        /// Канал комунікації.
        ///
        /// (The communication channel.)
        /// </param>
        /// <returns>
        /// Створений інтеграційний запит.
        ///
        /// (The created integration request.)
        /// </returns>
        public static DeleteContactRequest<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Login login,
            CommunicationChannel channel)
        {
            return new(aggregateId.Value, login.Value, channel);
        }

    }
}
