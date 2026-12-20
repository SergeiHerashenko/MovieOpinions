using Authorization.Application.Contracts.Verification;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає порт перевірки коду підтвердження в зовнішньому сервісі.
    ///
    /// (Defines the confirmation-code verification port.)
    /// </summary>
    public interface IVerificationSender
    {
        /// <summary>
        /// Перевіряє код для пов’язаного запису та заданого призначення.
        ///
        /// (Verifies the code for the associated record and purpose.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип значення ідентифікатора.
        ///
        /// (The identifier value type.)
        /// </typeparam>
        /// <param name="verificationCommand">
        /// Контракт запиту перевірки коду.
        ///
        /// (The code verification request contract.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх підтвердженої перевірки або очікувані помилки.
        ///
        /// (Successful verification or expected errors.)
        /// </returns>
        /// <remarks>
        /// Сам факт успішної HTTP-відповіді не підтверджує правильність коду;
        /// необхідно врахувати результат перевірки.
        ///
        /// (A successful HTTP response alone does not establish code validity;
        /// the verification result must be respected.)
        /// </remarks>і
        Task<Result> VerifyCodeAsync<TId>(
            VerificationRequest<TId> verificationCommand,
            CancellationToken cancellationToken = default);
    }
}
