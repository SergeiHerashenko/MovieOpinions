using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Features.Registration.ConfirmRegistration.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;

namespace Authorization.Application.Features.Registration.ConfirmRegistration
{
    /// <summary>
    /// Виконує локальні транзакційні переходи стану та завершення реєстрації.
    ///
    /// (Executes local transactional state transitions and registration completion.)
    /// </summary>
    /// <remarks>
    /// Кожен етап окремо завантажує pending з блокуванням за токеном і перевіряє його ідентифікатор. Зовнішні
    /// інтеграції не виконуються в цих транзакціях.
    ///
    /// (Each stage separately loads the pending registration with a lock by token and checks its identifier. External
    /// integrations are not executed within these transactions.)
    /// </remarks>
    internal sealed class ConfirmRegistrationTransactions
    {
        private static readonly TimeSpan RecoveryTimeout = TimeSpan.FromSeconds(10);

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        /// <summary>
        /// Приймає межу транзакції, репозиторій реєстрації та диспетчер змін агрегату.
        ///
        /// (Accepts the transaction boundary, registration repository, and aggregate change dispatcher.)
        /// </summary>
        /// <param name="unitOfWork">
        /// Межа локальної транзакційної роботи.
        ///
        /// (The local transaction boundary.)
        /// </param>
        /// <param name="userPendingRegistrationWriteRepository">
        /// Репозиторій блокуючого читання та запису незавершених реєстрацій.
        ///
        /// (The pending-registration locked-read and write repository.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер змін агрегатів для збереження.
        ///
        /// (The aggregate change persistence dispatcher.)
        /// </param>
        public ConfirmRegistrationTransactions(
            IUnitOfWork unitOfWork,
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _unitOfWork = unitOfWork;
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

        /// <summary>
        /// Переводить незавершену реєстрацію з Active у Processing і зберігає її зміни.
        ///
        /// (Transitions pending registration from Active to Processing and persists its changes.)
        /// </summary>
        /// <param name="pendingRegistrationId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="registrationToken">
        /// Доменний токен поточного сценарію реєстрації.
        ///
        /// (The domain token for the current registration workflow.)
        /// </param>
        /// <param name="now">
        /// Час поточної прикладної операції.
        ///
        /// (The current application operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх транзакційного переходу або очікувані помилки.
        ///
        /// (A successful transactional transition or expected errors.)
        /// </returns>
        public async Task<Result> StartProcessingAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            return await ExecuteWithPendingAsync(
                pendingRegistrationId,
                registrationToken,
                pending => pending.StartProcessing(registrationToken, now),
                cancellationToken
            );
        }

        /// <summary>
        /// Повертає незавершену реєстрацію зі стану Processing в Active після підтвердженої компенсації.
        ///
        /// (Returns pending registration from Processing to Active after confirmed compensation.)
        /// </summary>
        /// <param name="pendingRegistrationId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="registrationToken">
        /// Доменний токен поточного сценарію реєстрації.
        ///
        /// (The domain token for the current registration workflow.)
        /// </param>
        /// <param name="now">
        /// Час поточної прикладної операції.
        ///
        /// (The current application operation time.)
        /// </param>
        /// <returns>
        /// Успіх транзакційного повернення або очікувані помилки.
        ///
        /// (A successful transactional return or expected errors.)
        /// </returns>
        /// <remarks>
        /// Використовує незалежний обмежений бюджет відновлення, а не токен прямого виконання.
        /// Допустимість повернення після інтеграцій визначає викликач.
        ///
        /// (Uses an independent bounded recovery budget rather than the forward execution token.
        /// The caller determines whether return after integrations is safe.)
        /// </remarks>
        public async Task<Result> ReturnRegistrationToActiveAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken,
            DateTimeOffset now)
        {
            using var recoveryCancellation = new CancellationTokenSource(RecoveryTimeout);

            return await ExecuteWithPendingAsync(
                pendingRegistrationId,
                registrationToken,
                pending => pending.ReturnToActive(registrationToken, now),
                recoveryCancellation.Token
            );
        }

        /// <summary>
        /// Завершує незавершену реєстрацію та зберігає підготовленого користувача в одній локальній транзакції.
        ///
        /// (Completes pending registration and persists the prepared user in a single local transaction.)
        /// </summary>
        /// <param name="pendingRegistrationId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="registrationToken">
        /// Доменний токен поточного сценарію реєстрації.
        ///
        /// (The domain token for the current registration workflow.)
        /// </param>
        /// <param name="newUser">
        /// Підготовлений агрегат нового користувача.
        ///
        /// (The prepared new user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної прикладної операції.
        ///
        /// (The current application operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх завершення транзакції або очікувані помилки стану реєстрації.
        ///
        /// (Successful transaction completion or expected registration state errors.)
        /// </returns>
        /// <remarks>
        /// Зміни User передаються перед змінами pending.
        /// Виняток завершення транзакції не є підтвердженням відсутності commit;
        /// фактичний стан потрібно встановити окремо.
        ///
        /// (User changes are dispatched before pending-registration changes.
        /// A transaction completion exception does not establish absence of commit;
        /// the actual state requires separate inspection.)
        /// </remarks>
        public Task<Result> CompleteAsync(
            UserPendingRegistrationId pendingRegistrationId,
            RegistrationFlowToken registrationToken,
            User newUser,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            return _unitOfWork.ExecuteAsync(async ct =>
            {
                var pendingResult = await GetAndValidatePendingAsync(
                    pendingRegistrationId,
                    registrationToken,
                    ct
                );

                if (pendingResult.IsFailure)
                {
                    return Result.Failure(pendingResult.Errors);
                }

                var pending = pendingResult.Value;

                var completePending = pending.Complete(registrationToken, now);

                if (completePending.IsFailure)
                {
                    return Result.Failure(completePending.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(newUser.AggregateChanges, ct);

                await _aggregateChangesDispatcher.DispatchAsync(pending.AggregateChanges, ct);

                newUser.ClearAggregateChanges();
                pending.ClearAggregateChanges();

                return Result.Success();
            }, cancellationToken);
        }

        /// <summary>
        /// Виконує доменний перехід стану незавершеної реєстрації та зберігає зафіксовані зміни.
        ///
        /// (Executes a pending-registration domain state transition and persists its recorded changes.)
        /// </summary>
        /// <param name="userPendingRegistrationId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="registrationFlowToken">
        /// Токен незавершеної реєстрації.
        ///
        /// (The pending-registration flow token.)
        /// </param>
        /// <param name="domainAction">
        /// Доменна операція переходу стану завантаженого агрегату.
        ///
        /// (The domain state transition on the loaded aggregate.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат дозволеного переходу стану або очікувані помилки.
        ///
        /// (The allowed state transition result or expected errors.)
        /// </returns>
        /// <remarks>
        /// Доступ до агрегату та диспетчеризація змін виконуються в межах однієї UoW.
        /// У разі очікуваної відмови домену зміни не передаються.
        ///
        /// (Aggregate access and change dispatch occur within a single UoW.
        /// Changes are not dispatched when the domain returns an expected failure.)
        /// </remarks>
        private async Task<Result> ExecuteWithPendingAsync(
            UserPendingRegistrationId userPendingRegistrationId,
            RegistrationFlowToken registrationFlowToken,
            Func<UserPendingRegistration, Result> domainAction,
            CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.ExecuteAsync(async ct =>
            {
                var pendingResult = await GetAndValidatePendingAsync(
                    userPendingRegistrationId,
                    registrationFlowToken,
                    ct
                );

                if (pendingResult.IsFailure)
                {
                    return Result.Failure(pendingResult.Errors);
                }

                var pending = pendingResult.Value;

                var actionResult = domainAction(pending);

                if (actionResult.IsFailure)
                {
                    return Result.Failure(actionResult.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(pending.AggregateChanges, ct);

                pending.ClearAggregateChanges();

                return Result.Success();
            }, cancellationToken);
        }

        /// <summary>
        /// Завантажує реєстрацію з блокуванням та перевіряє відповідність очікуваного ідентифікатора.
        ///
        /// (Loads a registration with a lock and verifies its expected identifier.)
        /// </summary>
        /// <param name="expectedId">
        /// Очікуваний ідентифікатор незавершеної реєстрації.
        ///
        /// (The expected pending-registration identifier.)
        /// </param>
        /// <param name="registrationToken">
        /// Доменний токен поточного сценарію реєстрації.
        ///
        /// (The domain token for the current registration workflow.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Завантажений агрегат або помилка відсутнього токена.
        ///
        /// (The loaded aggregate or a missing-token error.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Завантажений за токеном агрегат має інший ідентифікатор.
        ///
        /// (The aggregate loaded by token has a different identifier.)
        /// </exception>
        private async Task<Result<UserPendingRegistration>> GetAndValidatePendingAsync(
            UserPendingRegistrationId expectedId,
            RegistrationFlowToken registrationToken,
            CancellationToken cancellationToken = default)
        {
            var pending = await _userPendingRegistrationWriteRepository.GetByTokenForUpdateAsync(
                registrationToken,
                cancellationToken
            );

            if (pending is null)
            {
                return Result<UserPendingRegistration>.Failure(
                    ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationTransactions>()
                );
            }

            if (!pending.Id.Equals(expectedId))
            {
                throw ApplicationDataInconsistencyException.IdentityMismatch<
                    ConfirmRegistrationTransactions,
                    UserPendingRegistrationId,
                    Guid>
                    (
                       nameof(pending.Id),
                       expectedId,
                       pending.Id,
                       OperationType.Read
                    );
            }

            return Result<UserPendingRegistration>.Success(pending);
        }
    }
}
