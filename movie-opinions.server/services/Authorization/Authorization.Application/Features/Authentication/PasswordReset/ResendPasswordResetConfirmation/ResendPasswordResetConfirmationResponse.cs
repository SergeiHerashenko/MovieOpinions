using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.ResendPasswordResetConfirmation
{
    public class ResendPasswordResetConfirmationResponse
    {
        public int RetryAfterSecond { get; }

        private ResendPasswordResetConfirmationResponse(int retryAfterSecond)
        {
            RetryAfterSecond = retryAfterSecond;
        }

        public static ResendPasswordResetConfirmationResponse Create(int retryAfterSecond)
        {
            if (retryAfterSecond <= 0)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<ResendPasswordResetConfirmationResponse>(
                    nameof(retryAfterSecond),
                    OperationType.Create
                );
            }

            return new ResendPasswordResetConfirmationResponse(retryAfterSecond);
        }
    }
}
