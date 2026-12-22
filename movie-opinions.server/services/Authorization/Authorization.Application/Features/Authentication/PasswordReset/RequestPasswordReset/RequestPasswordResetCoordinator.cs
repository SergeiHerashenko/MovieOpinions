using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    internal sealed class RequestPasswordResetCoordinator : IRequestPasswordResetCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserReadRepository _userReadRepository;
        private readonly ILogger<RequestPasswordResetCoordinator> _logger;

        public RequestPasswordResetCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserReadRepository userReadRepository,
            ILogger<RequestPasswordResetCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userReadRepository = userReadRepository;
            _logger = logger;
        }

        public async Task<Result<UserPasswordReset>> ProcessAsync(
            Login login,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.ResetPassword,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPasswordReset>.Failure(rateLimitResult.Errors);
            }

            var userExists = await _userReadRepository.ExistsByLoginAsync(login, cancellationToken);

            if (userExists)
            {

            }
        }
    }
}
