using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.AggregateChanges
{
    /// <summary>
    /// Зберігає створений агрегатом запит на відновлення пароля.
    ///
    /// (Persists a password reset request created by the aggregate.)
    /// </summary>
    /// <remarks>
    /// Запис виконується в транзакції сценарію, що створив запит.
    ///
    /// (The record is written within the transaction of the workflow that created the request.)
    /// </remarks>
    internal sealed class CreateUserPasswordResetHandler
        : IRequestHandler<AggregateChangeRequest<UserPasswordResetCreated>>
    {
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;

        /// <summary>
        /// Ініціалізує обробник створення запиту.
        ///
        /// (Initializes the request creation handler.)
        /// </summary>
        /// <param name="userPasswordResetWriteRepository">
        /// Репозиторій запису запитів на відновлення пароля.
        ///
        /// (The password reset request write repository.)
        /// </param>
        public CreateUserPasswordResetHandler(IUserPasswordResetWriteRepository userPasswordResetWriteRepository)
        {
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
        }

        /// <summary>
        /// Передає створену сутність із UserPasswordResetCreated до репозиторію.
        ///
        /// (Passes the entity created in UserPasswordResetCreated to the repository.)
        /// </summary>
        /// <param name="change">
        /// Повідомлення про створення запиту на відновлення пароля.
        ///
        /// (The password reset request creation message.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завдання виконання операції.
        ///
        /// (The operation task.)
        /// </returns>
        public async Task Handle(
            AggregateChangeRequest<UserPasswordResetCreated> change,
            CancellationToken cancellationToken = default)
        {
            await _userPasswordResetWriteRepository.CreateAsync(
                change.AggregateChange.UserPasswordReset,
                cancellationToken
            );
        }
    }
}
