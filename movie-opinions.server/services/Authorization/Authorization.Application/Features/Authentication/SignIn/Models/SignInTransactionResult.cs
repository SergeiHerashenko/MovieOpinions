using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Features.Authentication.SignIn.Models
{
    /// <summary>
    /// Зберігає результат транзакції входу та завантажений агрегат.
    ///
    /// (Holds the sign-in transaction result and the loaded aggregate.)
    /// </summary>
    /// <remarks>
    /// Агрегат потрібен для діагностики та публікації доменних подій після
    /// commit, зокрема при бізнес-відмові.
    ///
    /// (The aggregate supports diagnostics and post-commit domain event
    /// publication, including business rejections.)
    /// </remarks>
    internal sealed class SignInTransactionResult
    {
        /// <summary>
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null if no user exists.)
        /// </summary>
        public User? User { get; }

        /// <summary>
        /// Результат операції входу.
        ///
        /// (The sign-in operation result.)
        /// </summary>
        public Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>> Response { get; }

        /// <summary>
        /// Зберігає агрегат та сформовану відповідь.
        ///
        /// (Stores the aggregate and the prepared response.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null if no user exists.)
        /// </param>
        /// <param name="response">
        /// Результат операції входу.
        ///
        /// (The sign-in operation result.)
        /// </param>
        private SignInTransactionResult(User? user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>> response)
        {
            User = user;
            Response = response;
        }

        /// <summary>
        /// Формує звичайний Failure із наявним або відсутнім користувачем.
        ///
        /// (Creates a regular Failure with a present or missing user.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат або null за відсутності користувача.
        ///
        /// (The loaded aggregate or null if no user exists.)
        /// </param>
        /// <param name="errors">
        /// Колекція діагностичних помилок.
        ///
        /// (The collection of diagnostic errors.)
        /// </param>
        /// <returns>
        /// Результат транзакції зі звичайною відмовою.
        ///
        /// (The transaction result with a regular failure.)
        /// </returns>
        public static SignInTransactionResult Failure(User? user, IEnumerable<Error> errors)
        {
            return new(user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(errors));
        }

        /// <summary>
        /// Формує результат із готовою моделлю відповіді.
        ///
        /// (Creates a result with a prepared response model.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="response">
        /// Відповідь про успішний вхід або відмову з деталями.
        ///
        /// (The successful sign-in or detailed-denial response.)
        /// </param>
        /// <returns>
        /// Результат транзакції із зовнішнім Result.Success.
        ///
        /// (The transaction result with outer Result.Success.)
        /// </returns>
        /// <remarks>
        /// Модель відповіді може містити відмову в доступі.
        ///
        /// (The response model may represent access denial.)
        /// </remarks>
        public static SignInTransactionResult WithResponse(
            User user,
            AccessAwareResponse<Guid, SuccessfulLogin<Guid>> response)
        {
            return new(user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Success(response));
        }
    }
}
