using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.AggregateChanges;
using Authorization.Domain.Users.AggregateChanges.ResetPassword;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.AggregateChanges
{
    /// <summary>
    /// Застосовує зміну стану наявного запиту на відновлення пароля.
    ///
    /// (Applies a state change to an existing password reset request.)
    /// </summary>
    /// <remarks>
    /// Зміна зберігається в транзакції сценарію, що її спричинив.
    ///
    /// (The change is persisted within the transaction of the workflow that caused it.)
    /// </remarks>
    internal sealed class UpdateUserPasswordResetHandler
        : IRequestHandler<AggregateChangeRequest<UserPasswordResetUpdated>>
    {
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;

        /// <summary>
        /// Ініціалізує обробник оновлення запиту.
        ///
        /// (Initializes the request update handler.)
        /// </summary>
        /// <param name="userPasswordResetWriteRepository">
        /// Репозиторій запису запитів на відновлення пароля.
        ///
        /// (The password reset request write repository.)
        /// </param>
        public UpdateUserPasswordResetHandler(IUserPasswordResetWriteRepository userPasswordResetWriteRepository)
        {
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
        }

        /// <summary>
        /// Передає записану зміну UserPasswordResetUpdated до репозиторію.
        ///
        /// (Passes the recorded UserPasswordResetUpdated change to the repository.)
        /// </summary>
        /// <param name="change">
        /// Повідомлення зі зміною запиту на відновлення пароля.
        ///
        /// (The message containing the password reset request change.)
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
            AggregateChangeRequest<UserPasswordResetUpdated> change,
            CancellationToken cancellationToken = default)
        {
            await _userPasswordResetWriteRepository.UpdateAsync(change.AggregateChange, cancellationToken);
        }
    }
}
