using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.RateLimiting;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Errors.Users;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.RefreshTokens
{
    public class RefreshTokensCommandHandler
        : IRequestHandler<RefreshTokensCommand, Result<RefreshTokensResponse<Guid>>>
    {
        private readonly IRateLimiter _rateLimiter;
        private readonly IUserContext _userContext;
        private readonly IClock _clock;
        private readonly ILogger<RefreshTokensCommandHandler> _logger;

        private readonly IUserRefreshTokenWriteRepository _userRefreshTokenWriteRepository;
        private readonly IUserRefreshTokenReadRepository _userRefreshTokenReadRepository;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ITokenService _tokenService;

        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        public RefreshTokensCommandHandler(
            IRateLimiter rateLimiter,
            IUserContext userContext,
            IClock clock,
            ILogger<RefreshTokensCommandHandler> logger,
            IUserRefreshTokenWriteRepository userRefreshTokenWriteRepository,
            IUserRefreshTokenReadRepository userRefreshTokenReadRepository,
            IUserWriteRepository userWriteRepository,
            IUnitOfWork unitOfWork,
            ITokenService tokenService,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _rateLimiter = rateLimiter;
            _userContext = userContext;
            _clock = clock;
            _logger = logger;
            _userRefreshTokenWriteRepository = userRefreshTokenWriteRepository;
            _userRefreshTokenReadRepository = userRefreshTokenReadRepository;
            _userWriteRepository = userWriteRepository;
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

        public async Task<Result<RefreshTokensResponse<Guid>>> Handle(
            RefreshTokensCommand command,
            CancellationToken cancellationToken = default)
        {
            var refreshTokenResult = RefreshToken.Parse(command.RefreshToken);

            if (refreshTokenResult.IsFailure)
            {
                _logger.LogInformation(
                    "Token refresh rejected during token validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", refreshTokenResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(refreshTokenResult.Errors);
            }

            var refreshToken = refreshTokenResult.Value;

            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                _logger.LogInformation(
                    "Token refresh rejected during client IP validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", ipAddressResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;

            var rateLimitResult = await _rateLimiter.EnsureAllowedAsync(
                RateLimitAction.UpdatedRefrehToken,
                ipAddress,
                refreshToken.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                _logger.LogWarning(
                    "Token refresh rejected by rate limiting. " +
                    "IpAddress: {IpAddress}, ErrorCodes: {ErrorCodes}.",
                    ipAddress.Value,
                    string.Join(", ", rateLimitResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(rateLimitResult.Errors);
            }

            var readRefreshToken = await _userRefreshTokenReadRepository.GetByTokenAsync(
                refreshToken,
                cancellationToken
            );

            if (readRefreshToken is null)
            {
                _logger.LogInformation(
                    "Token refresh rejected: refresh token was not found."
                );

                return Result<RefreshTokensResponse<Guid>>.Failure(
                    UserApplicationErrors.RefreshTokenNotFound<RefreshTokensCommandHandler>()
                );
            }

            var userId = readRefreshToken.UserId;

            var result = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var currentUser = await _userWriteRepository.GetByIdForUpdateAsync(
                    userId,
                    ct
                );

                if (currentUser is null)
                {
                    return Result<RefreshTokensResponse<Guid>>.Failure(
                        UserApplicationErrors.UserNotFound<RefreshTokensCommandHandler>()
                    );
                }

                var token = await _userRefreshTokenWriteRepository.GetByTokenForUpdateAsync(
                    refreshToken,
                    ct
                );

                if (token is null)
                {
                    return Result<RefreshTokensResponse<Guid>>.Failure(
                        UserApplicationErrors.RefreshTokenNotFound<RefreshTokensCommandHandler>()
                    );
                }

                var consumeToken = currentUser.ConsumeRefreshToken(
                    token.Id,
                    _clock.UtcNow
                );

                if (consumeToken.IsFailure)
                {
                    if (currentUser.AggregateChanges.Any())
                    {
                        await _userWriteRepository.UpdateUserAsync(
                            currentUser,
                            ct
                        );

                        await _aggregateChangesDispatcher.DispatchAsync(
                            currentUser.AggregateChanges,
                            ct
                        );

                        currentUser.ClearAggregateChanges();
                    }

                    return Result<RefreshTokensResponse<Guid>>.Failure(consumeToken.Errors);
                }

                var newTokens = _tokenService.CreateUserSession(
                    currentUser,
                    ct
                );

                if (newTokens.IsFailure)
                {
                    return Result<RefreshTokensResponse<Guid>>.Failure(newTokens.Errors);
                }

                await _userWriteRepository.UpdateUserAsync(
                    currentUser,
                    ct
                );

                await _aggregateChangesDispatcher.DispatchAsync(
                    currentUser.AggregateChanges,
                    ct
                );

                currentUser.ClearAggregateChanges();

                var response = new RefreshTokensResponse<Guid>(
                    currentUser.Id.Value,
                    currentUser.Role,
                    newTokens.Value.AccessToken,
                    newTokens.Value.UserRefreshToken.RefreshToken.Value
                );

                return Result<RefreshTokensResponse<Guid>>.Success(response);
            }, cancellationToken);

            if (result.IsFailure)
            {
                _logger.LogInformation(
                    "Token refresh rejected. " +
                    "UserId: {UserId}, RefreshTokenId: {RefreshTokenId}, ErrorCodes: {ErrorCodes}.",
                    userId.Value,
                    readRefreshToken.Id.Value,
                    string.Join(", ", result.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );
            }
            else
            {
                _logger.LogDebug(
                    "Token refresh completed. " +
                    "UserId: {UserId}, PreviousRefreshTokenId: {PreviousRefreshTokenId}.",
                    userId.Value,
                    readRefreshToken.Id.Value
                );
            }

            return result;
        }
    }
}
