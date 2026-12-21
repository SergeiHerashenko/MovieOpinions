using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services.PasswordServices
{
    public interface IUserPasswordAttemptService
    {
        Result Process(User? user, string rawPassword, DateTimeOffset now);
    }
}
