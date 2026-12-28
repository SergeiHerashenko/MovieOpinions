using Authorization.Application.Common.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordReset.Errors
{
    public static class ConfirmPasswordResetErrors
    {
        public static Error NotFoundToken<TType>()
            => new(
                ApplicationErrorCodes.ConfirmResetPassword.NotFoundToken,
                "Reset password failed because no reset password " +
                $"was found for the supplied flow token. Owner: '{typeof(TType).Name}'.",
                ErrorType.NotFound
            );
    }
}
