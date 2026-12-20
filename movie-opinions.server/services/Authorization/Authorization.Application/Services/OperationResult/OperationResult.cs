using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Results;

namespace Authorization.Application.Services.OperationResult
{
    public sealed class UserOperationResult
    {
        public Result OperationResult { get; }

        public bool UserChanged { get; }

        private UserOperationResult(
            Result operationResult,
            bool userChanged)
        {
            OperationResult = operationResult;
            UserChanged = userChanged;
        }

        public static UserOperationResult Success()
            => new(Result.Success(), userChanged: false);

        public static UserOperationResult SuccessWithChanges()
            => new(Result.Success(), userChanged: true);

        public static UserOperationResult Failure(Error error)
            => new(Result.Failure(error), userChanged: false);

        public static UserOperationResult Failure(IEnumerable<Error> errors)
            => new(Result.Failure(errors), userChanged: false);

        public static UserOperationResult FailureWithChanges(Error error)
            => new(Result.Failure(error), userChanged: true);

        public static UserOperationResult FailureWithChanges(IEnumerable<Error> errors)
            => new(Result.Failure(errors), userChanged: true);
    }
}
