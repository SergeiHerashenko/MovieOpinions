using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationResponse
    {
        public int RetryAfterSeconds { get; }

        private ResendPasswordResetConfirmationResponse(int retryAfterSeconds)
        {
            RetryAfterSeconds = retryAfterSeconds;
        }

        public static ResendPasswordResetConfirmationResponse Create(int retryAfterSeconds)
        {
            if (retryAfterSeconds <= 0)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<ResendPasswordResetConfirmationResponse>(
                    nameof(retryAfterSeconds),
                    OperationType.Create
                );
            }

            return new ResendPasswordResetConfirmationResponse(retryAfterSeconds);
        }
    }
}
