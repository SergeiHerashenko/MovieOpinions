using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersDeletion.ValueObjects.DeletionReasons.Errors
{
    /// <summary>
    /// Надає очікувані доменні помилки валідації
    /// причини видалення користувача.
    ///
    /// (Provides expected domain errors for validating
    /// a user deletion reason.)
    /// </summary>
    public static class DeletionReasonErrors
    {
        public static Error TooLongReason<TType>()
            => new(
                DomainErrorCodes.DeletionReason.TooLongReason,
                $"Deletion reason exceeds the maximum allowed length. " +
                $"Owner: '{typeof(TType).Name}'.",
                ErrorType.Validation
            );
    }
}
