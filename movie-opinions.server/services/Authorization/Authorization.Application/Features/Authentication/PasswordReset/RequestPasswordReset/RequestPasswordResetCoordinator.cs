using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    internal sealed class RequestPasswordResetCoordinator : IRequestPasswordResetCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<RequestPasswordResetCoordinator> _logger;

        public RequestPasswordResetCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserWriteRepository userWriteRepository,
            IClock clock,
            IUnitOfWork unitOfWork,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<RequestPasswordResetCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userWriteRepository = userWriteRepository;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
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

            cancellationToken.ThrowIfCancellationRequested();

            var resetPasswordResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByLoginForUpdateAsync(login, ct);

                if (user is null)
                {
                    return Result<(User user, UserPasswordReset reset)>.Failure(
                        ApplicationUserErrors.UserNotFound<RequestPasswordResetCoordinator>()
                    );
                }

                var now = _clock.UtcNow;

                var resetResult = user.RequestPasswordReset(now);

                if (resetResult.IsFailure)
                {
                    return Result<(User user, UserPasswordReset reset)>.Failure(resetResult.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                user.ClearAggregateChanges();

                return Result<(User user, UserPasswordReset reset)>.Success((user, resetResult.Value));
            }, cancellationToken);

            if (resetPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected. LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    login.Type,
                    string.Join(", ", resetPasswordResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<UserPasswordReset>.Failure(resetPasswordResult.Errors);
            }

            var (updatedUser, resetPassword) = resetPasswordResult.Value;

            _logger.LogInformation(
                "Reset password saved. ResetPasswordId: {ResetPasswordId}, " +
                "LoginType: {LoginType}.",
                resetPassword.Id.Value,
                login.Type
            );

            await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

            updatedUser.ClearDomainEvents();

            return Result<UserPasswordReset>.Success(resetPassword);
        }
    }
}
