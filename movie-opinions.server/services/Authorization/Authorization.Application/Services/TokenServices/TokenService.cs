using Authorization.Application.Abstractions.Security;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Security;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;

namespace Authorization.Application.Services.TokenServices
{
    /// <summary>
    /// Підготовлює користувацьку сесію, формуючи access-токен і
    /// створюючи refresh-токен в агрегаті User.
    ///
    /// (Prepares a user session by generating an access token and
    /// creating a refresh token on the User aggregate.)
    /// </summary>
    /// <remarks>
    /// Сервіс не працює з репозиторієм;
    /// сформовані зміни агрегату зберігає прикладний сценарій.
    ///
    /// (The service does not access a repository;
    /// the application workflow persists the recorded aggregate changes.)
    /// </remarks>
    public class TokenService : ITokenService
    {
        private readonly IUserContext _userContext;
        private readonly IUserJwtProvider _userJwtProvider;

        /// <summary>
        /// Приймає джерело контексту поточного запиту та провайдер access-токена.
        ///
        /// (Accepts the current request context source and access-token provider.)
        /// </summary>
        /// <param name="userContext">
        /// Джерело IP-адреси, пристрою та місцезнаходження поточного запиту.
        ///
        /// (The current request IP address, device, and location source.)
        /// </param>
        /// <param name="userJwtProvider">
        /// Провайдер формування access-токена.
        ///
        /// (The access-token generation provider.)
        /// </param>
        public TokenService(
            IUserContext userContext,
            IUserJwtProvider userJwtProvider)
        {
            _userContext = userContext;
            _userJwtProvider = userJwtProvider;
        }

        /// <summary>
        /// Перевіряє контекст IP-адреси, формує access-токен
        /// і створює доменний refresh-токен користувача.
        ///
        /// (Validates the IP address context, generates an access token,
        /// and creates the user domain refresh token.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної прикладної операції.
        ///
        /// (The current application operation time.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Підготовлені токени або очікувані помилки IP-адреси чи створення refresh-токена.
        ///
        /// (The prepared tokens or expected IP address or refresh-token creation errors.)
        /// </returns>
        /// <remarks>
        /// Успіх повертає фактичну створену сутність refresh-токена.
        /// Агрегат User вже містить зафіксовані зміни, але їх збереження належить викликачу.
        ///
        /// (Success returns the actual created refresh-token entity.
        /// The User aggregate already contains recorded changes, but persistence belongs to the caller.)
        /// </remarks>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не передано обов’язковий агрегат користувача.
        ///
        /// (The required user aggregate was not supplied.)
        /// </exception>
        public Result<TokenResponse> CreateUserSession(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default,
            IpAddress? ipAddress = null,
            DeviceInfo? deviceInfo = null)
        {
            if (user is null)
            {
                throw ApplicationDataInconsistencyException.Empty<TokenService>(
                    nameof(user),
                    OperationType.Create
                );
            }

            cancellationToken.ThrowIfCancellationRequested();

            if (ipAddress is null)
            {
                var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

                if (ipAddressResult.IsFailure)
                {
                    return Result<TokenResponse>.Failure(ipAddressResult.Errors);
                }

                ipAddress = ipAddressResult.Value;
            }

            deviceInfo ??= _userContext.InfoDevice();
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
