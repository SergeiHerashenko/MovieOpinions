using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.LogOut
{
    /// <summary>
    /// Координує ідемпотентне завершення сесії поточного користувача
    /// через відкликання переданого refresh-токена.
    ///
    /// (Coordinates idempotent termination of the current user session
    /// by revoking the supplied refresh token.)
    /// </summary>
    /// <remarks>
    /// Користувач і токен завантажуються під блокуваннями в одній транзакції.
    /// Поля кореня та AggregateChanges зберігаються разом.
    /// Відсутній, чужий або вже завершений токен дає нейтральний успіх.
    ///
    /// (The user and token are loaded under locks in one transaction.
    /// Root fields and AggregateChanges are persisted together.
    /// A missing, foreign, or already terminated token produces a neutral success.)
    /// </remarks>
    public class LogOutCommandHandler : IRequestHandler<LogOutCommand, Result>
    {
        private readonly IUserContext _userContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly ILogger<LogOutCommandHandler> _logger;

        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;

        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        /// <summary>
        /// Приймає залежності контексту запиту, транзакційного збереження
        /// та журналювання результату виходу.
        ///
        /// (Accepts request-context, transactional persistence,
        /// and logout-result logging dependencies.)
        /// </summary>
        /// <param name="userContext">
        /// Контекст поточного авторизованого користувача.
        ///
        /// (The current authenticated user context.)
        /// </param>
        /// <param name="unitOfWork">
        /// Межа транзакції виходу.
        ///
        /// (The logout transaction boundary.)
        /// </param>
        /// <param name="clock">
        /// Джерело часу відкликання токена.
        ///
        /// (The clock used for token revocation.)
        /// </param>
        /// <param name="logger">
        /// Журнал результатів виходу та відхилених запитів.
        ///
        /// (The logger for logout outcomes and rejected requests.)
        /// </param>
        /// <param name="userWriteRepository">
        /// Завантаження користувача під блокуванням і збереження полів кореня.
        ///
        /// (Loads the user under a lock and persists aggregate-root fields.)
        /// </param>
        /// <param name="userRefreshTokenWriteRepository">
        /// Пошук і блокування refresh-токена.
        ///
        /// (Looks up and locks the refresh token.)
        /// </param>
        /// <param name="aggregateChangesDispatcher">
        /// Збереження змін токена в тій самій транзакції.
        ///
        /// (Persists token changes in the same transaction.)
        /// </param>
        public LogOutCommandHandler(
            IUserContext userContext,
            IUnitOfWork unitOfWork,
            IClock clock,
            ILogger<LogOutCommandHandler> logger,
            IUserWriteRepository userWriteRepository,
            IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _userContext = userContext;
            _unitOfWork = unitOfWork;
            _clock = clock;
            _logger = logger;
            _userWriteRepository = userWriteRepository;
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

        /// <summary>
        /// Перевіряє вхідний токен і його власника, викликає доменне відкликання
        /// та зберігає зміни користувача й токена в одній транзакції.
        ///
        /// (Validates the incoming token and its owner, invokes domain revocation,
        /// and persists user and token changes in one transaction.)
        /// </summary>
        /// <remarks>
        /// Повторний вихід, відсутній користувач чи токен, чужий токен
        /// або його відсутність у поточній колекції агрегату повертають успіх без змін.
        /// Якщо під час відкликання Active переходить у Expired, цей стан також зберігається.
        /// Підсумок завершеної транзакції журналюється без секретного значення токена.
        ///
        /// (Repeated logout, a missing user or token, a foreign token,
        /// or a token absent from the aggregate current collection return success without changes.
        /// If revocation changes Active to Expired, that state is persisted as well.
        /// The completed transaction outcome is logged without the secret token value.)
        /// </remarks>
        /// <param name="command">
        /// Команда зі значенням refresh-токена сесії.
        ///
        /// (The command containing the session refresh-token value.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Успіх після завершення сесії або нейтрального завершення запиту без змін;
        /// інакше — помилки розбору токена чи доменної операції відкликання.
        ///
        /// (Success after terminating the session or completing the request without changes;
        /// otherwise, token-parsing or domain-revocation errors.)
        /// </returns>
        public async Task<Result> Handle(
            LogOutCommand command,
            CancellationToken cancellationToken = default)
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
                var userResult = await _userWriteRepository.GetByIdForUpdateAsync(
                    userId,
                    ct
                );

                if (userResult is null)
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

                if (!userResult.ContainsRefreshToken(refreshToken.RefreshToken))
                {
                    return Result.Success();
                }

                var revokeResult = userResult.RevokeRefreshToken(
                    refreshToken.Id,
                    _clock.UtcNow
                );

                var expiredDuringRevocation =
                    revokeResult.IsFailure &&
                    revokeResult.Errors.All(error =>
                        error.Code == DomainErrorCodes.TokenStatus.ExpiredToken.Value
                    );

                if (revokeResult.IsFailure && !expiredDuringRevocation)
                {
                    return Result.Failure(revokeResult.Errors);
                }

                await _userWriteRepository.UpdateUserAsync(
                    userResult,
                    ct
                );

                await _aggregateChangesDispatcher.DispatchAsync(
                    userResult.AggregateChanges,
                    ct
                );

                userResult.ClearAggregateChanges();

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
