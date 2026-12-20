using Authorization.Application.Contracts.Contacts;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає порт створення та видалення контакту в зовнішньому сервісі.
    ///
    /// (Defines the external contact creation and deletion port.)
    /// </summary>
    /// <remarks>
    /// Невідомий результат віддаленої операції не є підтвердженою відмовою.
    /// Реалізація повинна відрізняти ці випадки.
    ///
    /// (An unknown remote operation outcome is not a confirmed failure.
    /// The implementation must distinguish these cases.)
    /// </remarks>
    public interface IContactsSender
    {
        /// <summary>
        /// Надсилає запит на створення контакту.
        ///
        /// (Sends a contact creation request.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="request">
        /// Контракт запиту до зовнішнього сервісу.
        ///
        /// (The external-service request contract.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підтверджений успіх створення або підтверджена відмова без створення ресурсу.
        ///
        /// (Confirmed creation success or a confirmed rejection without resource creation.)
        /// </returns>
        /// <remarks>
        /// Якщо фактичний наслідок операції не можна визначити,
        /// реалізація повинна повідомити про невідомий результат,
        /// а не повертати звичайну підтверджену відмову.
        ///
        /// (If the actual effect cannot be determined, the
        /// implementation must report an unknown outcome instead of a
        /// confirmed rejection.)
        /// </remarks>
        Task<Result> SendCreateContactRequestAsync<TId>(
            CreateContactRequest<TId> request,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Надсилає запит на видалення контакту.
        ///
        /// (Sends a contact deletion request.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="request">
        /// Контракт запиту до зовнішнього сервісу.
        ///
        /// (The external-service request contract.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підтверджений успіх видалення або очікувана помилка компенсації.
        ///
        /// (Confirmed deletion success or an expected compensation error.)
        /// </returns>
        /// <remarks>
        /// Невдале видалення не підтверджує успішної компенсації.
        ///
        /// (Failed deletion does not establish successful compensation.)
        /// </remarks>
        Task<Result> SendDeleteContactRequestAsync<TId>(
            DeleteContactRequest<TId> request,
            CancellationToken cancellationToken = default);
    }
}
