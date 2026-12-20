using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;

namespace Authorization.Application.Features.Registration.StartRegistration.Interfaces
{
    /// <summary>
    /// Визначає спільний сценарій початку реєстрації незалежно від типу логіна.
    ///
    /// (Defines the shared registration-start workflow independent of login type.)
    /// </summary>
    internal interface IStartRegistrationFlowCoordinator
    {
        /// <summary>
        /// Координує перевірки запиту, підготовку пароля
        /// та створення або поновлення незавершеної реєстрації.
        ///
        /// (Coordinates request checks, password preparation,
        /// and pending-registration creation or renewal.)
        /// </summary>
        /// <param name="login">
        /// Доменний логін користувача.
        ///
        /// (The domain user login.)
        /// </param>
        /// <param name="rawPassword">
        /// Новий пароль у відкритому вигляді.
        ///
        /// (The new plaintext password.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Успішний результат з актуальним агрегатом або очікувані помилки сценарію.
        ///
        /// (A successful result with the current aggregate or the expected workflow errors.)
        /// </returns>
        /// <remarks>
        /// Після успіху повертається саме актуальний агрегат;
        /// поновлення простроченої реєстрації може створити інший
        /// екземпляр.
        ///
        /// (On success, the current aggregate is returned;
        /// refreshing an expired registration may create a different
        /// instance.)
        /// </remarks>
        Task<Result<UserPendingRegistration>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default);
    }
}
