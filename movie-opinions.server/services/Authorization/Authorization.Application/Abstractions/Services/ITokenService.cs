using Authorization.Application.Common.Security;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Services
{
    public interface ITokenService
    {
        Result<TokenResponse> CreateUserSession(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default);
    }
}
