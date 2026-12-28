using Authorization.Application.Common.Models;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Models
{
    /// <summary>
    /// Зберігає результат транзакції підтвердження запиту та завантажений агрегат користувача.
    ///
    /// (Holds the password reset request confirmation transaction result and the loaded user aggregate.)
    /// </summary>
    /// <remarks>
    /// Агрегат зберігається для діагностики та обробки доменних подій після commit, у тому числі при відмові
    /// в доступі.
    ///
    /// (The aggregate is retained for diagnostics and post-commit domain event dispatch, including access
    /// denials.)
    /// </remarks>
    internal sealed class ConfirmPasswordResetTransactionResult
    {
        /// <summary>
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null when the user is missing.)
        /// </summary>
        public User? User { get; }

        /// <summary>
        /// Результат підтвердження з типізованим токеном, деталями відмови в доступі або очікуваними помилками.
        ///
        /// (The confirmation result with a strongly typed token, access-denial details, or expected errors.)
        /// </summary>
        public Result<AccessAwareResponse<Guid, PasswordResetFlowToken>> Response { get; }

        /// <summary>
        /// Зберігає агрегат та сформований результат транзакції.
        ///
        /// (Stores the aggregate and the prepared transaction result.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null when the user is missing.)
        /// </param>
        /// <param name="response">
        /// Результат підтвердження запиту.
        ///
        /// (The request confirmation result.)
        /// </param>
        private ConfirmPasswordResetTransactionResult(
            User? user,
            Result<AccessAwareResponse<Guid, PasswordResetFlowToken>> response)
        {
            User = user;
            Response = response;
        }

        /// <summary>
        /// Формує результат транзакції з колекцією очікуваних помилок та зберігає завантажений агрегат.
        ///
        /// (Creates a transaction result with a collection of expected errors while retaining the loaded
        /// aggregate.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null when the user is missing.)
        /// </param>
        /// <param name="errors">
        /// Колекція очікуваних помилок сценарію.
        ///
        /// (The collection of expected workflow errors.)
        /// </param>
        /// <returns>
        /// Результат транзакції зі звичайною відмовою.
        ///
        /// (The transaction result with a regular failure.)
        /// </returns>
        public static ConfirmPasswordResetTransactionResult Failure(User? user, IEnumerable<Error> errors)
        {
            return new(user, Result<AccessAwareResponse<Guid, PasswordResetFlowToken>>.Failure(errors));
        }

        /// <summary>
        /// Формує результат транзакції з однією очікуваною помилкою.
        ///
        /// (Creates a transaction result with a single expected error.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null when the user is missing.)
        /// </param>
        /// <param name="error">
        /// Очікувана помилка сценарію.
        ///
        /// (The expected workflow error.)
        /// </param>
        /// <returns>
        /// Результат транзакції зі звичайною відмовою.
        ///
        /// (The transaction result with a regular failure.)
        /// </returns>
        public static ConfirmPasswordResetTransactionResult Failure(User? user, Error error)
        {
            return Failure(user, new[] { error });
        }

        /// <summary>
        /// Формує результат транзакції з підготовленою моделлю відповіді та агрегатом користувача.
        ///
        /// (Creates a transaction result with the prepared response model and the user aggregate.)
        /// </summary>
        /// <remarks>
        /// Зовнішній успіх може містити відмову в доступі з деталями, а не виданий токен.
        ///
        /// (Outer success may contain a detailed access denial rather than an issued token.)
        /// </remarks>
        /// <param name="user">
        /// Завантажений агрегат користувача.
        ///
        /// (The loaded user aggregate.)
        /// </param>
        /// <param name="response">
        /// Модель відповіді з токеном або деталями відмови в доступі.
        ///
        /// (The response model with the token or access-denial details.)
        /// </param>
        /// <returns>
        /// Результат транзакції із зовнішнім Result.Success.
        ///
        /// (The transaction result with an outer Result.Success.)
        /// </returns>
        public static ConfirmPasswordResetTransactionResult WithResponse(
            User user,
            AccessAwareResponse<Guid, PasswordResetFlowToken> response)
        {
            return new(user, Result<AccessAwareResponse<Guid, PasswordResetFlowToken>>.Success(response));
        }
    }
}
