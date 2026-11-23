using Authorization.Application.Contracts.Common;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Contracts.Contacts
{
    /// <summary>
    /// Містить дані запиту на видалення контакту користувача.
    ///
    /// (Contains data for a user contact deletion request.)
    /// </summary>
    public sealed class DeleteContactRequest<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор власника контакту.
        ///
        /// (The scalar ID of the contact owner.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Значення контакту у вибраному каналі зв’язку.
        ///
        /// (The contact value in the selected communication channel.)
        /// </summary>
        public string ContactValue { get; }

        /// <summary>
        /// Канал зв’язку, до якого належить контакт.
        ///
        /// (The communication channel of the contact.)
        /// </summary>
        public CommunicationChannel Channel { get; }

        /// <summary>
        /// Ініціалізує запит видалення контакту скалярним ID власника, значенням і каналом контакту.
        ///
        /// (Initializes a contact deletion request with the scalar owner ID, contact value, and channel.)
        /// </summary>
        internal DeleteContactRequest(
            TId userId,
            string contactValue,
            CommunicationChannel communicationChannel)
        {
            UserId = userId;
            ContactValue = contactValue;
            Channel = communicationChannel;
        }
    }

    /// <summary>
    /// Формує контракти видалення контакту з доменних значень.
    ///
    /// (Builds contact deletion contracts from domain values.)
    /// </summary>
    public static class DeleteContactRequest
    {
        /// <summary>
        /// Формує запит на видалення контакту зі скалярних значень доменного ID та логіна.
        ///
        /// (Builds a contact deletion request using the scalar values of the domain ID and login.)
        /// </summary>
        public static DeleteContactRequest<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            Login login,
            CommunicationChannel channel)
        {
            return new(
                aggregateId.Value,
                login.Value,
                channel
            );
        }

    }
}
