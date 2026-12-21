using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;

namespace Authorization.Application.Services.AccessServices.Step
{
    internal sealed class DeletionCheck<TMarker> : IAccessStep<TMarker>
    {
        public int Priority => 1;

        public AccessCheckResult<Guid> Execute(User user, DateTimeOffset now)
        {
            var deletionResult = user.GetDeletion();

            if (deletionResult.IsFailure)
            {
                return AccessCheckResult<Guid>.Allowed();
            }

            var deletion = deletionResult.Value;

            if (!deletion.IsPermanentlyDeleted)
            {
                var finalizeResult = user.TryFinalizeDeletion(now);

                if (finalizeResult.IsFailure)
                {
                    var deletionNotFound = finalizeResult.Errors.Any(error =>
                        error.Code == DomainErrorCodes.UserDeletion.UserNotDeleted.Value);

                    if (deletionNotFound)
                    {
                        throw ApplicationDataInconsistencyException.Empty<DeletionCheck<TMarker>>(
                            nameof(deletion),
                            OperationType.Read,
                            "The deletion record disappeared during finalization."
                        );
                    }

                    return AccessCheckResult<Guid>.Denied(
                        finalizeResult.Errors,
                        DeletedUserDetails.Create(user.Id, deletion.RestoreUntil)
                    );
                }
            }

            return AccessCheckResult<Guid>.Denied(
                UserDeletionErrors.RestorationPeriodExpired<DeletionCheck<TMarker>>(),
                PermanentlyDeletedUserDetails.Create(user.Id)
            );
        }
    }
}
