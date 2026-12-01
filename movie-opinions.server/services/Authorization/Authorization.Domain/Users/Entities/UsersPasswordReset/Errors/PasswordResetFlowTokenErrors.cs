using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.Errors
{
    public static class PasswordResetFlowTokenErrors
    {
        public static Error Empty<TType>()
            => new(
                DomainErrorCodes.PasswordResetFlowToken.Empty,
                "",
                ErrorType.Validation
            );

        public static Error InvalidLength<TType>(
            int actualLength,
            int expectedLength)
            => new(
                DomainErrorCodes.PasswordResetFlowToken.Empty,
                "",
                ErrorType.Validation
            );

        public static Error InvalidFormat<TType>()
            => new(
                DomainErrorCodes.PasswordResetFlowToken.Empty,
                "",
                ErrorType.Validation
            );

        public static Error ResetTokenMismatch<TType>()
           => new(
               DomainErrorCodes.PasswordResetFlowToken.ResetTokenMismatch,
               "",
               ErrorType.Validation
           );
    }
}
