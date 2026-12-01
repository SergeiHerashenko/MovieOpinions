using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;
using Authorization.Domain.UsersPendingRegistration.Enums;

namespace Authorization.Domain.UsersPendingRegistration.Errors
{
    /// <summary>
    /// Створює очікувані доменні помилки перевірки токена, строку чинності та
    /// допустимості переходів статусу незавершеної реєстрації.
    ///
    /// (Creates expected domain errors for pending registration token checks,
    /// lifetime checks, and allowed status transitions.)
    /// </summary>
    /// <remarks>
    /// Повідомлення містять внутрішню діагностику з назвою доменного типу та, за
    /// потреби, статусами переходу.
    ///
    /// (Messages contain internal diagnostics with the domain type name and, when
    /// applicable, transition statuses.)
    /// </remarks>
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

        public static Error RegistrationNotExpired<TType>()
            => new(
                DomainErrorCodes.PendingRegistration.RegistrationNotExpired,
                $"Pending registration expiration failed for type '{typeof(TType).Name}': " +
                "the registration flow has not expired yet.",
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
