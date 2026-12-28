using Authorization.Application.Common.Models;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.PasswordResetFlowTokens;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Models
{
    internal sealed class ConfirmPasswordResetTransactionResult
    {
        public User? User { get; }

        public Result<AccessAwareResponse<Guid, PasswordResetFlowToken>> Response { get; }

        private ConfirmPasswordResetTransactionResult(
            User? user,
            Result<AccessAwareResponse<Guid, PasswordResetFlowToken>> response)
        {
            User = user;
            Response = response;
        }

        public static ConfirmPasswordResetTransactionResult Failure(User? user, IEnumerable<Error> errors)
        {
            return new(user, Result<AccessAwareResponse<Guid, PasswordResetFlowToken>>.Failure(errors));
        }

        public static ConfirmPasswordResetTransactionResult Failure(User? user, Error error)
        {
            return Failure(user, new[] { error });
        }

        public static ConfirmPasswordResetTransactionResult WithResponse(
            User? user,
            AccessAwareResponse<Guid, PasswordResetFlowToken> response)
        {
            return new(user, Result<AccessAwareResponse<Guid, PasswordResetFlowToken>>.Success(response));
        }
    }
}
