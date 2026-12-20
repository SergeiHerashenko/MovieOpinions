using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Registration.ResendRegistrationConfirmation
{
    public class ResendRegistrationConfirmationResponse
    {
        public int RetryAfterSeconds { get; }

        private ResendRegistrationConfirmationResponse(int retryAfterSeconds)
        {
            RetryAfterSeconds = retryAfterSeconds;
        }

        public static ResendRegistrationConfirmationResponse Create(int retryAfterSeconds)
        {
            if (retryAfterSeconds <= 0)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<ResendRegistrationConfirmationResponse>(
                    nameof(retryAfterSeconds),
                    OperationType.Create
                );
            }

            return new ResendRegistrationConfirmationResponse(retryAfterSeconds);
        }
    }
}
