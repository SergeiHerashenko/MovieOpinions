using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Security;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Services.TokenServices
{
    public class TokenService : ITokenService
    {
        private readonly IUserContext _userContext;
        private readonly IUserJwtProvider _userJwtProvider;

        public TokenService(
            IUserContext userContext,
            IUserJwtProvider userJwtProvider)
        {
            _userContext = userContext;
            _userJwtProvider = userJwtProvider;
        }

        public Result<TokenResponse> CreateUserSession(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            if (user is null)
            {
                throw ApplicationDataInconsistencyException.Empty<TokenService>(
                    nameof(user),
                    OperationType.Create
                );
            }

            cancellationToken.ThrowIfCancellationRequested();

            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<TokenResponse>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;
            var deviceInfo = _userContext.InfoDevice();
            var location = _userContext.GetLocation();

            var userSessionDTO = UserSessionDTO.Create(user.Id, user.Login, user.Role);

            var accessToken = _userJwtProvider.GenerateAccessToken(userSessionDTO);

            cancellationToken.ThrowIfCancellationRequested();

            var createTokenResult = user.CreateRefreshToken(deviceInfo, ipAddress, now, location);

            if (createTokenResult.IsFailure)
            {
                return Result<TokenResponse>.Failure(createTokenResult.Errors);
            }

            var tokens = new TokenResponse()
            {
                AccessToken = accessToken,
                UserRefreshToken = createTokenResult.Value
            };

            return Result<TokenResponse>.Success(tokens);
        }
    }
}
