using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Services.AccessServices
{
    internal sealed class AccessService<TMarker> : IAccessService<TMarker>
    {
        private readonly IReadOnlyList<IAccessStep<TMarker>> _steps;

        public AccessService(IEnumerable<IAccessStep<TMarker>> steps)
        {
            _steps = steps.OrderBy(step => step.Priority).ToArray();

            if (_steps.Count == 0)
            {
                throw ApplicationDataInconsistencyException.Empty<AccessService<TMarker>>(
                    nameof(_steps),
                    OperationType.Create,
                    $"No access steps registered for '{typeof(TMarker).Name}'."
                );
            }
        }

        public AccessCheckResult<Guid> CheckUserAccess(User user, DateTimeOffset now)
        {
            foreach (var step in _steps)
            {
                var result = step.Execute(user, now);

                if (result.OperationResult.IsFailure)
                {
                    return result;
                }
            }

            return AccessCheckResult<Guid>.Allowed();
        }
    }
}
