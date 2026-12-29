using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.RateLimiting;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Authorization.Application.Features.Authentication.PasswordReset.CompletePasswordReset
{
    internal class CompletePasswordResetCommandHandler : IRequestHandler<CompletePasswordResetCommand, Result>
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IClock _clock;
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IPasswordCreationService _passwordCreationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<CompletePasswordResetCommandHandler> _logger;

        public CompletePasswordResetCommandHandler(
            IRequestRateLimitService requestRateLimitService,
            IClock clock,
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IPasswordCreationService passwordCreationService,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IUserPasswordResetWriteRepository userPasswordResetWriteRepository,
            IPasswordHasher passwordHasher,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<CompletePasswordResetCommandHandler> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _clock = clock;
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _passwordCreationService = passwordCreationService;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
            _passwordHasher = passwordHasher;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        public async Task<Result> Handle(
            CompletePasswordResetCommand command,
            CancellationToken cancellationToken = default)
        {
            var passwordResetFlowTokenResult = PasswordResetFlowToken.Parse(command.PasswordResetFlowToken);

            if (passwordResetFlowTokenResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during token validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", passwordResetFlowTokenResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(passwordResetFlowTokenResult.Errors);
            }

            var passwordResetFlowToken = passwordResetFlowTokenResult.Value;

            var rateLimitIdentifier = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(passwordResetFlowToken.Value))
            );

            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.CompletePasswordReset,
                rateLimitIdentifier,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result.Failure(rateLimitResult.Errors);
            }

            var userPasswordResetIdResult = UserPasswordResetId.Parse(command.ResetPasswordId);

            if (userPasswordResetIdResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during identifier validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", userPasswordResetIdResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(userPasswordResetIdResult.Errors);
            }

            var resetPasswordId = userPasswordResetIdResult.Value;

            var resetPassword = await _userPasswordResetReadRepository.GetActiveByIdAsync(
                resetPasswordId,
                cancellationToken
            );

            if (resetPassword is null)
            {
                _logger.LogInformation(
                    "Password reset completion rejected. " +
                    "Reason: ResetPasswordNotFound, " +
                    "ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(PasswordResetErrors.NotFoundReset<CompletePasswordResetCommandHandler>());
            }

            if (!resetPassword.IsActive(_clock.UtcNow))
            {
                _logger.LogInformation(
                    "Password reset completion rejected. " +
                    "Reason: ResetPasswordExpired, " +
                    "ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(PasswordResetErrors.ExpiredReset<CompletePasswordResetCommandHandler>());
            }

            if (!resetPassword.PasswordResetFlowToken.Equals(passwordResetFlowToken))
            {
                _logger.LogInformation(
                    "Password reset completion rejected. Reason: TokenMismatch, ResetPasswordId: {ResetPasswordId}.",
                    resetPasswordId.Value
                );

                return Result.Failure(
                    PasswordResetFlowTokenErrors.ResetTokenMismatch<CompletePasswordResetCommandHandler>()
                );
            }

            var plainPasswordResult = PlainPassword.Create(command.NewPassword);

            if (plainPasswordResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion rejected during password validation. " +
                    "ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    resetPasswordId.Value,
                    string.Join(", ", plainPasswordResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(plainPasswordResult.Errors);
            }

            var plainPassword = plainPasswordResult.Value;

            var passwordResult = _passwordCreationService.Create(command.NewPassword);

            if (passwordResult.IsFailure)
            {
                return Result.Failure(passwordResult.Errors);
            }

            var password = passwordResult.Value;

            var completePassword = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(resetPassword.UserId, ct);

                if (user is null)
                {
                    return Result<User>.Failure(
                        ApplicationUserErrors.UserNotFound<CompletePasswordResetCommandHandler>()
                    );
                }

                var currentReset = await _userPasswordResetWriteRepository.GetActiveByIdForUpdateAsync(
                    resetPasswordId,
                    ct
                );

                if (currentReset is null)
                {
                    return Result<User>.Failure(
                        PasswordResetErrors.NotFoundReset<CompletePasswordResetCommandHandler>()
                    );
                }

                if (!currentReset.UserId.Equals(user.Id))
                {
                    throw ApplicationDataInconsistencyException
                        .IdentityMismatch<CompletePasswordResetCommandHandler, UserId, Guid>(
                            nameof(currentReset.UserId),
                            user.Id,
                            currentReset.UserId,
                            OperationType.Read,
                            context: new Dictionary<string, object>
                            {
                                ["ResetPasswordId"] = currentReset.Id.Value
                            }
                        );
                }

                var now = _clock.UtcNow;

                var completeReset = user.ConfirmResetPassword(
                    passwordResetFlowToken,
                    currentReset.Id,
                    plainPassword,
                    password,
                    _passwordHasher.VerifyPassword,
                    now
                );

                if (completeReset.IsFailure)
                {
                    return Result<User>.Failure(completeReset.Errors);
                }

                await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                user.ClearAggregateChanges();

                return Result<User>.Success(user);
            }, cancellationToken);

            if (completePassword.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset completion failed. " +
                    "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    resetPassword.UserId.Value,
                    resetPasswordId.Value,
                    string.Join(", ", completePassword.Errors.Select(error => error.Code).Distinct())
                );

                return Result.Failure(completePassword.Errors);
            }

            var updatedUser = completePassword.Value;

            _logger.LogInformation(
                "Password reset completed successfully. UserId: {UserId}, ResetPasswordId: {ResetPasswordId}.",
                updatedUser.Id.Value,
                resetPasswordId.Value
            );

            await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

            updatedUser.ClearDomainEvents();

            return Result.Success();
        }
    }
}
