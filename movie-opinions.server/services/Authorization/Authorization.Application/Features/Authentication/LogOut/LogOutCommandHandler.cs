using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.RefreshTokens;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Виконує завершення сесії поточного автентифікованого
    /// користувача за переданим refresh-токеном.
    ///
    /// (Terminates a current authenticated user’s session identified
    /// by the supplied refresh token.)
    /// </summary>
    /// <remarks>
    /// Виконує сценарій у транзакції з блокуванням спочатку
    /// користувача, потім токена. Відсутній, чужий або вже
    /// завершений токен не спричиняє повторних змін. Доступ
    /// до системи не перевіряється, оскільки він не є умовою
    /// завершення сесії.
    ///
    /// (Runs the workflow in a transaction, locking the user before
    /// the token. A missing, foreign, or already terminated token
    /// does not cause repeated changes. User access is not checked
    /// because it is not a precondition for session termination.)
    /// </remarks>
    public class LogOutCommandHandler : IRequestHandler<LogOutCommand, Result>
    {
        private readonly IUserContext _userContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LogOutCommandHandler> _logger;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        /// <summary>
        /// Приймає залежності для транзакційного завершення сесії.
        ///
        /// (Accepts the dependencies for transactional session termination.)
        /// </summary>
        /// <param name="userContext">
        /// Контекст автентифікованого користувача.
        ///
        /// (The authenticated user context.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа локальної транзакції сценарію.
        ///
        /// (The local workflow transaction boundary.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики результатів виходу.
        ///
        /// (The logger for logout outcome diagnostics.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Репозиторій завантаження агрегату користувача з блокуванням.
        ///
        /// (The repository for loading the user aggregate with a write lock.)
        /// </param>
        /// <param name="userRefreshTokenWriteRepository">
        /// Репозиторій пошуку refresh-токена з блокуванням.
        ///
        /// (The repository for locating a refresh token with a write lock.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу UTC для доменної операції.
        ///
        /// (The UTC clock for the domain operation.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Диспетчер змін агрегату для їх збереження.
        ///
        /// (The aggregate change dispatcher used for persistence.)
        /// </param>
        public LogOutCommandHandler(
            IUserContext userContext,
            IUnitOfWork unitOfWork,
            ILogger<LogOutCommandHandler> logger,
            IUserWriteRepository userWriteRepository,
            IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository,
            IClock clock,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _userContext = userContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userWriteRepository = userWriteRepository;
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
            _clock = clock;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

        /// <summary>
        /// Перевіряє структуру токена, його належність користувачу
        /// та завершує відповідну сесію, якщо зміна ще необхідна.
        ///
        /// (Validates token structure and ownership and terminates the
        /// corresponding session when a state change is still required.)
        /// </summary>
        /// <param name="command">
        /// Команда зі значенням refresh-токена для завершення сесії.
        ///
        /// (The command carrying the refresh-token value for termination.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування прикладного сценарію.
        ///
        /// (The application workflow cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх після завершення сесії або за відсутності змін.
        /// Очікувані помилки структури токена чи доменної операції
        /// повертаються як Failure.
        ///
        /// (Success after session termination or when no changes are
        /// needed. Expected token-format or domain-operation errors
        /// are returned as Failure.)
        /// </returns>
        /// <remarks>
        /// Успішна доменна операція переводить чинний токен у
        /// Revoked, а прострочений зі статусом Active — в Expired.
        /// Зміни токена та кореня агрегату зберігаються в одній
        /// транзакції. Доменні події цей сценарій не створює.
        ///
        /// (A successful domain operation marks a valid token Revoked
        /// and a time-expired token with Active status Expired.
        /// Token and aggregate-root changes are persisted in the same
        /// transaction. This workflow does not produce domain events.)
        /// </remarks>
        public async Task<Result> Handle(LogOutCommand command, CancellationToken cancellationToken = default)
        {
            var userId = UserId.Restore(_userContext.GetUserId());

            var refreshTokenResult = RefreshToken.Parse(command.RefreshToken);

            if (refreshTokenResult.IsFailure)
            {
                _logger.LogInformation(
                    "Logout request rejected during token validation. " +
                    "UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                    userId.Value,
                    string.Join(", ", refreshTokenResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result.Failure(refreshTokenResult.Errors);
            }

            var result = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(userId, ct);

                if (user is null)
                {
                    return Result.Success();
                }

                var refreshToken = await _userRefreshTokenWriteRepository.GetByTokenForUpdateAsync(
                    refreshTokenResult.Value,
                    ct
                );

                if (refreshToken is null)
                {
                    return Result.Success();
                }

                if (!refreshToken.UserId.Equals(userId))
                {
                    _logger.LogWarning(
                        "Logout received a refresh token belonging to another user. " +
                        "UserId: {UserId}, RefreshTokenId: {RefreshTokenId}.",
                        userId.Value,
                        refreshToken.Id.Value
                    );

                    return Result.Success();
                }

                if (!user.ContainsRefreshToken(refreshToken.RefreshToken))
                {
                    return Result.Success();
                }

                var revokeResult = user.RevokeRefreshToken(refreshToken.Id, _clock.UtcNow);

                if (revokeResult.IsFailure)
                {
                    return Result.Failure(revokeResult.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                user.ClearAggregateChanges();

                return Result.Success();
            }, cancellationToken);

            if (result.IsFailure)
            {
                _logger.LogWarning(
                    "Logout request failed. UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                    userId.Value,
                    string.Join(", ", result.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );
            }
            else
            {
                _logger.LogInformation(
                    "Logout request completed. UserId: {UserId}.",
                    userId.Value
                );
            }

            return result;
        }
    }
}
