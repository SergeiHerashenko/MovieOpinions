using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.UsersPendingRegistration.Enums;

namespace Authorization.Domain.UsersPendingRegistration.Errors
{
    /// <summary>
    /// Містить очікувані помилки переходів стану незавершеної реєстрації.
    /// Повідомлення призначені для внутрішньої діагностики та не містять токенів.
    ///
    /// (Contains expected failures of pending registration status transitions.
    /// Messages are intended for internal diagnostics and contain no tokens.)
    /// </summary>
    public static class PendingRegistrationErrors
    {
        public static Error InvalidFlowToken<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.InvalidFlowToken,
                $"Pending registration operation failed for type '{typeof(TType).Name}': " +
                "the provided flow token does not match the current flow.",
                ErrorType.Forbidden
            );

        public static Error ExpiredRegistration<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.ExpiredRegistration,
                $"Pending registration processing failed for type '{typeof(TType).Name}': " +
                "the registration flow has expired.",
                ErrorType.Forbidden
            );

        public static Error InvalidStatusTransition<TType>(
            PendingRegistrationStatus currentStatus,
            PendingRegistrationStatus targetStatus)
            => new(
                DomainErrorCodes.PendingRegistration.InvalidStatusTransition,
                $"Pending registration status transition failed for type '{typeof(TType).Name}': " +
                $"transition from '{currentStatus}' to '{targetStatus}' is not allowed.",
                ErrorType.Conflict
            );
    }
}
