using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Errors;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Marker;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Models;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;
using Authorization.Domain.Users.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest
{
    internal class ConfirmPasswordResetRequestCommandHandler
        : IRequestHandler<
            ConfirmPasswordResetRequestCommand,
            Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>>
    {
        private readonly ConfirmPasswordResetRequestPreconditions _confirmPasswordResetRequestPreconditions;
        private readonly ConfirmPasswordResetRequestPreparation _confirmPasswordResetRequestPreparation;
        private readonly IClock _clock;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IUserPasswordResetWriteRepository _userPasswordResetWriteRepository;
        private readonly IAccessService<IConfirmPasswordResetRequestMarker> _accessService;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly ILogger<ConfirmPasswordResetRequestCommandHandler> _logger;

        public ConfirmPasswordResetRequestCommandHandler(
            ConfirmPasswordResetRequestPreconditions confirmPasswordResetRequestPreconditions,
            ConfirmPasswordResetRequestPreparation confirmPasswordResetRequestPreparation,
            IClock clock,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IUserPasswordResetWriteRepository userPasswordResetWriteRepository,
            IAccessService<IConfirmPasswordResetRequestMarker> accessService,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            ILogger<ConfirmPasswordResetRequestCommandHandler> logger)
        {
            _confirmPasswordResetRequestPreconditions = confirmPasswordResetRequestPreconditions;
            _confirmPasswordResetRequestPreparation = confirmPasswordResetRequestPreparation;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _userPasswordResetWriteRepository = userPasswordResetWriteRepository;
            _accessService = accessService;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _logger = logger;
        }

        public async Task<Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>> Handle(
            ConfirmPasswordResetRequestCommand command,
            CancellationToken cancellationToken = default)
        {
            var preconditionsResult = await _confirmPasswordResetRequestPreconditions.EnsureCanProceedAsync(
                command.ResetPasswordId,
                cancellationToken
            );

            if (preconditionsResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    preconditionsResult.Errors
                );
            }

            var resetPasswordId = preconditionsResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var preparationTime = _clock.UtcNow;

            var preparationResult = await _confirmPasswordResetRequestPreparation.PrepareAsync(
                resetPasswordId,
                command.VerificationValue,
                preparationTime,
                cancellationToken
            );

            if (preparationResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    preparationResult.Errors
                );
            }

            cancellationToken.ThrowIfCancellationRequested();

            var confirmPasswordResetRequestResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(preparationResult.Value, ct);

                if (user is null)
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        ApplicationUserErrors.UserNotFound<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var userPasswordReset = await _userPasswordResetWriteRepository.GetActiveByIdForUpdateAsync(
                    resetPasswordId,
                    ct
                );

                if (userPasswordReset is null)
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        PasswordResetErrors.NotFoundReset<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var now = _clock.UtcNow;

                if (!userPasswordReset.UserId.Equals(user.Id))
                {
                    throw ApplicationDataInconsistencyException
                        .IdentityMismatch<ConfirmPasswordResetRequestCommandHandler, UserId, Guid>(
                            nameof(userPasswordReset.UserId),
                            user.Id,
                            userPasswordReset.UserId,
                            OperationType.Read,
                            context: new Dictionary<string, object>
                            {
                                ["ResetPasswordId"] = userPasswordReset.Id.Value
                            }
                        );
                }

                if (!userPasswordReset.IsActive(now))
                {
                    return ConfirmPasswordResetTransactionResult.Failure(
                        user,
                        PasswordResetErrors.ExpiredReset<ConfirmPasswordResetRequestCommandHandler>()
                    );
                }

                var accessResult = _accessService.CheckUserAccess(user, now);

                if (user.AggregateChanges.Count > 0)
                {
                    await _aggregateChangesDispatcher.DispatchAsync(user.AggregateChanges, ct);

                    user.ClearAggregateChanges();
                }

                if (accessResult.OperationResult.IsFailure)
                {
                    if (accessResult.Details is NoAccessDetails<Guid>)
                    {
                        return ConfirmPasswordResetTransactionResult.Failure(user, accessResult.OperationResult.Errors);
                    }

                    var response = AccessAwareResponse<Guid, PasswordResetFlowToken>.Denied(
                        accessResult.OperationResult.Errors,
                        accessResult.Details
                    );

                    return ConfirmPasswordResetTransactionResult.WithResponse(user, response);
                }

                var token = AccessAwareResponse<Guid, PasswordResetFlowToken>.Success(
                    userPasswordReset.PasswordResetFlowToken
                );

                return ConfirmPasswordResetTransactionResult.WithResponse(user, token);
            }, cancellationToken);

            var updatedUser = confirmPasswordResetRequestResult.User;

            if (updatedUser is not null && updatedUser.DomainEvents.Count > 0)
            {
                await _domainEventDispatcher.DispatchAsync(updatedUser.DomainEvents, cancellationToken);

                updatedUser.ClearDomainEvents();
            }

            var transactionResponse = confirmPasswordResetRequestResult.Response;
            var userId = confirmPasswordResetRequestResult.User?.Id.Value;

            if (transactionResponse.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request confirmation failed. " +
                    "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, ErrorCodes: {ErrorCodes}.",
                    userId,
                    resetPasswordId.Value,
                    string.Join(", ", transactionResponse.Errors.Select(error => error.Code).Distinct())
                );

                return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Failure(
                    transactionResponse.Errors
                );
            }

            switch (transactionResponse.Value)
            {
                case AccessAwareResponse<Guid, PasswordResetFlowToken>.SuccessResponse success:
                    {
                        _logger.LogInformation(
                            "Password reset request confirmation succeeded. " +
                            "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}.",
                            userId,
                            resetPasswordId.Value
                        );

                        var response = AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>.Success(
                            new ConfirmPasswordResetRequestResponse(success.Details.Value)
                        );

                        return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Success(
                            response
                        );
                    }

                case AccessAwareResponse<Guid, PasswordResetFlowToken>.DeniedResponse denied:
                    {
                        _logger.LogInformation(
                            "Password reset request confirmation denied. " +
                            "UserId: {UserId}, ResetPasswordId: {ResetPasswordId}, " +
                            "DetailsType: {DetailsType}, ErrorCodes: {ErrorCodes}.",
                            userId,
                            resetPasswordId.Value,
                            denied.Details.GetType().Name,
                            string.Join(", ", denied.Errors.Select(error => error.Code).Distinct())
                        );

                        var response = AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>.Denied(
                            denied.Errors,
                            denied.Details
                        );

                        return Result<AccessAwareResponse<Guid, ConfirmPasswordResetRequestResponse>>.Success(
                            response
                        );
                    }

                default:
                    throw ApplicationInvalidOperationException
                        .UnsupportedValue<ConfirmPasswordResetRequestCommandHandler>(
                            nameof(transactionResponse),
                            OperationType.Read
                        );
            }
        }
    }
}
