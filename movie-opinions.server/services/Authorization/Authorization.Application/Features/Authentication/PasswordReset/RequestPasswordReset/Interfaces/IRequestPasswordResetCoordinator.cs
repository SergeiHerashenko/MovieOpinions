using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersPasswordReset;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces
{
    /// <summary>
    /// Визначає спільний сценарій початку відновлення пароля незалежно від типу логіна.
    ///
    /// (Defines the shared password reset initiation workflow regardless of login type.)
    /// </summary>
    internal interface IRequestPasswordResetCoordinator
    {
        /// <summary>
        /// Обробляє запит на відновлення пароля за перевіреним доменним логіном.
        ///
        /// (Processes a password reset request using a validated domain login.)
        /// </summary>
        /// <param name="login">
        /// Перевірений доменний логін користувача.
        ///
        /// (The validated domain user login.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Створений запит на відновлення пароля або очікувані помилки.
        ///
        /// (The created password reset request or expected errors.)
        /// </returns>
        Task<Result<UserPasswordReset>> ProcessAsync(Login login, CancellationToken cancellationToken = default);
    }
}
