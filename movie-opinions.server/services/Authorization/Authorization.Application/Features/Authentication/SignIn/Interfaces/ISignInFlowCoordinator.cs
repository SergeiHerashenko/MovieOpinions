using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;

namespace Authorization.Application.Features.Authentication.SignIn.Interfaces
{
    /// <summary>
    /// Визначає спільний сценарій входу за підготовленим логіном.
    ///
    /// (Defines the common sign-in workflow for a prepared login.)
    /// </summary>
    internal interface ISignInFlowCoordinator
    {
        /// <summary>
        /// Виконує вхід користувача та формує відповідь.
        ///
        /// (Performs user sign-in and builds the response.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="rawPassword">
        /// Пароль у відкритому вигляді.
        ///
        /// (The plaintext password.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат входу: помилка, успіх із сесією або відмова з деталями.
        ///
        /// (The sign-in result: failure, success with a session, or denial with
        /// details.)
        /// </returns>
        Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default);
    }
}
