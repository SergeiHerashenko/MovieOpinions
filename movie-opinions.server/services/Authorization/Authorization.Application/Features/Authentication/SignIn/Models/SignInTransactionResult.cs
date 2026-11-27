using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Features.Authentication.SignIn.Models
{
    /// <summary>
    /// Поєднує агрегат після транзакції з відповіддю сценарію входу.
    ///
    /// (Combines the aggregate returned by the transaction with the sign-in workflow response.)
    /// </summary>
    /// <remarks>
    /// Внутрішня Response може містити відмову, навіть якщо транзакція успішно зберегла невдалу спробу або
    /// актуалізацію стану. User зберігає події для обробки після commit.
    ///
    /// (The inner Response may be a failure even when the transaction successfully persisted a failed attempt or a
    /// state update. User retains the events to dispatch after commit.)
    /// </remarks>
    public sealed class SignInTransactionResult
    {
        /// <summary>
        /// Агрегат, доменні події якого потрібно обробити після успішного завершення транзакції.
        ///
        /// (The aggregate whose domain events are to be dispatched after the transaction succeeds.)
        /// </summary>
        public User User { get; }

        /// <summary>
        /// Відповідь сценарію входу, яка може містити очікувану відмову незалежно від успіху транзакції.
        ///
        /// (The sign-in workflow response, which may be an expected failure independently of transaction success.)
        /// </summary>
        public Result<SignInResponse<Guid>> Response { get; }

        /// <summary>
        /// Зберігає агрегат і відповідь для завершення сценарію після транзакції.
        ///
        /// (Stores the aggregate and response used to complete the workflow after the transaction.)
        /// </summary>
        /// <param name="user">
        /// Завантажений агрегат користувача.
        ///
        /// (The loaded user aggregate.)
        /// </param>
        /// <param name="response">
        /// Підготовлена відповідь сценарію, включно з очікуваною відмовою.
        ///
        /// (The prepared workflow response, including an expected failure.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Користувач або відповідь дорівнюють null.
        ///
        /// (The user or response is null.)
        /// </exception>
        public SignInTransactionResult(
            User user,
            Result<SignInResponse<Guid>> response)
        {
            if (user is null)
            {
                throw ApplicationDataInconsistencyException.Empty<SignInTransactionResult>(
                    nameof(user),
                    OperationType.Create
                );
            }

            if (response is null)
            {
                throw ApplicationDataInconsistencyException.Empty<SignInTransactionResult>(
                    nameof(response),
                    OperationType.Create
                );
            }

            User = user;
            Response = response;
        }
    }
}
