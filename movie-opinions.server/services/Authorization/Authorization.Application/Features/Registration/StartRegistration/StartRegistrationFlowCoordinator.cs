using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Registration.StartRegistration.Errors;
using Authorization.Application.Features.Registration.StartRegistration.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.UsersPendingRegistration;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration
{
    public class StartRegistrationFlowCoordinator : IStartRegistrationFlowCoordinator
    {
        private IRequestRateLimitService _requestRateLimitService;
        private IUserWriteRepository _userWriteRepository;
        private readonly ILogger<StartRegistrationFlowCoordinator> _logger;

        public StartRegistrationFlowCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserWriteRepository userWriteRepository,
            ILogger<StartRegistrationFlowCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userWriteRepository = userWriteRepository;
            _logger = logger;
        }

        public async Task<Result<UserPendingRegistration>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.StartRegistration,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<UserPendingRegistration>.Failure(rateLimitResult.Errors);
            }

            var userExists = await _userWriteRepository.ExistsByLoginAsync(login, cancellationToken);

            if (userExists)
            {
                _logger.LogInformation(
                    "Registration request rejected. Reason: AccountAlreadyExists, LoginType: {LoginType}.",
                    login.Type
                );

                return Result<UserPendingRegistration>.Failure(
                    StartRegistrationErrors.UserAlreadyExists<StartRegistrationFlowCoordinator>()
                );
            }
        }
    }
}
