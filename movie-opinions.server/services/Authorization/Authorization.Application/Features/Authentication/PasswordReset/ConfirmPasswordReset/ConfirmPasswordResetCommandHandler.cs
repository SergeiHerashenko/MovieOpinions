using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Errors;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Marker;
using Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Preparation;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset
{
    internal class ConfirmPasswordResetCommandHandler : IRequestHandler<ConfirmPasswordResetCommand, Result>
    {
        private readonly ConfirmPasswordResetPreconditions _confirmPasswordResetPreconditions;
        private readonly ConfirmPasswordResetPreparation _confirmPasswordResetPreparation;
        private readonly IClock _clock;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;
        private readonly IAccessService<IConfirmPasswordResetMarker> _accessService;

        public ConfirmPasswordResetCommandHandler(
            ConfirmPasswordResetPreconditions confirmPasswordResetPreconditions,
            ConfirmPasswordResetPreparation confirmPasswordResetPreparation,
            IClock clock,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            IAccessService<IConfirmPasswordResetMarker> accessService)
        {
            _confirmPasswordResetPreconditions = confirmPasswordResetPreconditions;
            _confirmPasswordResetPreparation = confirmPasswordResetPreparation;
            _clock = clock;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _accessService = accessService;
        }

        public async Task<Result> Handle(
            ConfirmPasswordResetCommand command,
            CancellationToken cancellationToken = default)
        {
            var now = _clock.UtcNow;

            var preconditionsResult = await _confirmPasswordResetPreconditions.EnsureCanProceedAsync(
                command.PasswordResetFlowToken,
                cancellationToken
            );

            if (preconditionsResult.IsFailure)
            {
                return Result.Failure(preconditionsResult.Errors);
            }

            var passwordResetToken = preconditionsResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var preparationResult = await _confirmPasswordResetPreparation.PrepareAsync(
                passwordResetToken,
                command.VerificationValue,
                now,
                cancellationToken
            );

            if (preparationResult.IsFailure)
            {
                return Result.Failure(preparationResult.Errors);
            }

            cancellationToken.ThrowIfCancellationRequested();

            var confirmPasswordResetResult = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var user = await _userWriteRepository.GetByIdForUpdateAsync(preparationResult.Value.Id, ct);

                if (user is null)
                {
                    return Result.Failure(ApplicationUserErrors.UserNotFound<ConfirmPasswordResetCommandHandler>());
                }

                var accessResult = _accessService.CheckUserAccess(user, now);

                if (accessResult.OperationResult.IsFailure)
                {
                    if (accessResult.Details is NoAccessDetails<Guid>)
                    {
                        return Result.Failure();
                    }
                }
            }, cancellationToken);
        }
    }
}
