using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає передавання запитів створення та видалення контактів до сервісу контактів.
    ///
    /// (Defines submission of contact creation and deletion requests to the contacts service.)
    /// </summary>
    public interface IContactsSender
    {
        /// <summary>
        /// Передає запит на створення контакту для вказаного користувача.
        ///
        /// (Submits a request to create a contact for the specified user.)
        /// </summary>
        /// <returns>
        /// Результат виконання запиту зовнішнім сервісом.
        ///
        /// (The result of the request to the external service.)
        /// </returns>
        Task<Result> SendCreateContactRequestAsync<TId>(
            CreateContactRequest<TId> request,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає запит на видалення вказаного контакту користувача.
        ///
        /// (Submits a request to delete the specified user contact.)
        /// </summary>
        /// <returns>
        /// Результат виконання запиту зовнішнім сервісом.
        ///
        /// (The result of the request to the external service.)
        /// </returns>
        Task<Result> SendDeleteContactRequestAsync<TId>(
            DeleteContactRequest<TId> request,
            CancellationToken cancellationToken = default);
    }
}
