using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Security;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Services.Tokens
{
    /// <summary>
    /// Готує access-токен і доменний refresh-токен із даних користувача та поточного запиту.
    ///
    /// (Prepares an access token and a domain refresh token from user and current-request data.)
    /// </summary>
    public class TokenService : ITokenService
    {
        private readonly IUserContext _userContext;
        private readonly IUserJwtProvider _userJwtProvider;
        private readonly IClock _clock;

        /// <summary>
        /// Приймає контекст запиту, провайдер access-токена та джерело часу.
        ///
        /// (Accepts the request context, access-token provider, and clock.)
        /// </summary>
        public TokenService(
            IUserContext userContext,
            IUserJwtProvider userJwtProvider,
            IClock clock)
        {
            _userContext = userContext;
            _userJwtProvider = userJwtProvider;
            _clock = clock;
        }

        /// <summary>
        /// Перевіряє IP-адресу, формує access-токен і додає refresh-токен до агрегату користувача.
        ///
        /// (Validates the IP address, creates an access token, and adds a refresh token to the user aggregate.)
        /// </summary>
        /// <remarks>
        /// Доменний виклик записує UserRefreshTokenCreated у зміни агрегату. Збереження цих змін виконує сценарій у
        /// своїй транзакції.
        ///
        /// (The domain call records UserRefreshTokenCreated among aggregate changes. The calling use case persists
        /// those changes in its transaction.)
        /// </remarks>
        /// <returns>
        /// Підготовлені токени або очікувані помилки IP-адреси чи створення refresh-токена.
        ///
        /// (Prepared tokens or expected IP-address or refresh-token creation errors.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Переданий користувач дорівнює null.
        ///
        /// (The supplied user is null.)
        /// </exception>
        public Result<TokenResponse> CreateUserSession(
            User user,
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

            var userSessionDTO = UserSessionDTO.Create(
                user.Id,
                user.Login,
                user.Role
            );

            var accessToken = _userJwtProvider.GenerateAccessToken(userSessionDTO);

            cancellationToken.ThrowIfCancellationRequested();

            var now = _clock.UtcNow;

            var createTokenResult = user.CreateRefreshToken(
                deviceInfo,
                ipAddress,
                now,
                location
            );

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
