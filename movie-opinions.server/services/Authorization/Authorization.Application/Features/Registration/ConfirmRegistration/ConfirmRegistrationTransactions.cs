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
    internal sealed class ConfirmRegistrationTransactions
    {
        private static readonly TimeSpan RecoveryTimeout = TimeSpan.FromSeconds(10);

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserPendingRegistrationWriteRepository _userPendingRegistrationWriteRepository;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;

        public ConfirmRegistrationTransactions(
            IUnitOfWork unitOfWork,
            IUserPendingRegistrationWriteRepository userPendingRegistrationWriteRepository,
            IAggregateChangesDispatcher aggregateChangesDispatcher)
        {
            _unitOfWork = unitOfWork;
            _userPendingRegistrationWriteRepository = userPendingRegistrationWriteRepository;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
        }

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
