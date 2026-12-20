using Authorization.Application.Services.OperationResult;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.PasswordServices
{
    public interface IUserPasswordAttemptService
    {
        UserOperationResult Process(User? user, string rawPassword, DateTimeOffset now);
    }
}
