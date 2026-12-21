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
    public class LogOutCommandHandler : IRequestHandler<LogOutCommand, Result>
    {
        private readonly IUserContext _userContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LogOutCommandHandler> _logger;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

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
