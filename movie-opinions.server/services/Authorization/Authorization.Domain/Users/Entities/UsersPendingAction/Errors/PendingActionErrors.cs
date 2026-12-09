using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPendingAction.Errors
{
    /// <summary>
    /// Містить очікувані доменні помилки, пов’язані
    /// з підтвердженням і життєвим циклом відкладених дій.
    ///
    /// (Contains expected domain errors related to confirmation
    /// and the lifecycle of pending actions.)
    /// </summary>
    public static class PendingActionErrors
    {
        public static Error ExpiredAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.ExpiredAction,
                $"Pending action processing failed for type '{typeof(TType).Name}': " +
                "the action has expired.",
                ErrorType.Conflict
            );

        public static Error ActionAlreadyExists<TType>()
            => new(
                DomainErrorCodes.PendingAction.ActionAlreadyExists,
                $"A pending action already exists. Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );

        public static Error EmptyAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.EmptyAction,
                $"Pending action is empty or missing. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error NotFoundAction<TType>()
            => new(
                DomainErrorCodes.PendingAction.NotFoundAction,
                $"Pending action was not found. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );

        public static Error InvalidActionType<TType>()
            => new(
                DomainErrorCodes.PendingAction.InvalidActionType,
                $"The current pending action type does not match the requested operation. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Conflict
            );
    }
}
