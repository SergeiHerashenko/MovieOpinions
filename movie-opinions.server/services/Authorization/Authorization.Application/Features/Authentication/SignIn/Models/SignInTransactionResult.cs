using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Features.Authentication.SignIn.Models
{
    internal sealed class SignInTransactionResult
    {
        public User? User { get; }

        public Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>> Response { get; }

        private SignInTransactionResult(User? user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>> response)
        {
            User = user;
            Response = response;
        }

        public static SignInTransactionResult Failure(User? user, IEnumerable<Error> errors)
        {
            return new(user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(errors));
        }

        public static SignInTransactionResult WithResponse(
            User user,
            AccessAwareResponse<Guid, SuccessfulLogin<Guid>> response)
        {
            return new(user, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Success(response));
        }
    }
}
