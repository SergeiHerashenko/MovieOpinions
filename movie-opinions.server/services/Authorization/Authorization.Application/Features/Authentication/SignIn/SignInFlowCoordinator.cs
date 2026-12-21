using Authorization.Application.Abstractions.AggregateChanges;
using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Events;
using Authorization.Application.Abstractions.Persistence;
using Authorization.Application.Abstractions.Persistence.WriteRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Abstractions.Services.PasswordServices;
using Authorization.Application.Abstractions.UserContext;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Models;
using Authorization.Application.Common.RateLimiting;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Marker;
using Authorization.Application.Features.Authentication.SignIn.Models;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.DevicesInfo;
using Authorization.Domain.Users.Entities.UsersRefreshToken.ValueObjects.IpAddresses;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn
{
    internal sealed class SignInFlowCoordinator : ISignInFlowCoordinator
    {
        private readonly IRequestRateLimitService _requestRateLimitService;
        private readonly IUserContext _userContext;
        private readonly IUserPasswordAttemptService _userPasswordAttemptService;
        private readonly IAccessService<ISignInMarker> _accessService;
        private readonly ITokenService _tokenService;
        private readonly IClock _clock;
        private readonly IAggregateChangesDispatcher _aggregateChangesDispatcher;
        private readonly IDomainEventDispatcher _domainEventDispatcher;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserWriteRepository _userWriteRepository;

        private readonly ILogger<SignInFlowCoordinator> _logger;

        public SignInFlowCoordinator(
            IRequestRateLimitService requestRateLimitService,
            IUserContext userContext,
            IUserPasswordAttemptService userPasswordAttemptService,
            IAccessService<ISignInMarker> accessService,
            ITokenService tokenService,
            IClock clock,
            IAggregateChangesDispatcher aggregateChangesDispatcher,
            IDomainEventDispatcher domainEventDispatcher,
            IUnitOfWork unitOfWork,
            IUserWriteRepository userWriteRepository,
            ILogger<SignInFlowCoordinator> logger)
        {
            _requestRateLimitService = requestRateLimitService;
            _userContext = userContext;
            _userPasswordAttemptService = userPasswordAttemptService;
            _accessService = accessService;
            _tokenService = tokenService;
            _clock = clock;
            _aggregateChangesDispatcher = aggregateChangesDispatcher;
            _domainEventDispatcher = domainEventDispatcher;
            _unitOfWork = unitOfWork;
            _userWriteRepository = userWriteRepository;
            _logger = logger;
        }

        public async Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> ProcessAsync(
            Login login,
            string rawPassword,
            CancellationToken cancellationToken = default)
        {
            var rateLimitResult = await _requestRateLimitService.EnsureAllowedAsync(
                RateLimitAction.SignIn,
                login.Value,
                cancellationToken
            );

            if (rateLimitResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(rateLimitResult.Errors);
            }

            var deviceInfo = _userContext.InfoDevice();
            var ipAddressResult = IpAddress.Create(_userContext.GetIpAddress());

            if (ipAddressResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(ipAddressResult.Errors);
            }

            var ipAddress = ipAddressResult.Value;

            cancellationToken.ThrowIfCancellationRequested();

            var signInTransaction = await _unitOfWork.ExecuteAsync(async ct =>
            {
                var currentUser = await _userWriteRepository.GetByLoginForUpdateAsync(login, ct);

                var now = _clock.UtcNow;

                var result = ProcessSignIn(currentUser, rawPassword, deviceInfo, ipAddress, now, ct);

                if (currentUser is not null)
                {
                    await _aggregateChangesDispatcher.DispatchAsync(currentUser.AggregateChanges, ct);

                    currentUser.ClearAggregateChanges();
                }

                return result;
            }, cancellationToken);

            LogSignInResult(login, signInTransaction);

            if (signInTransaction.User is not null)
            {
                await _domainEventDispatcher.DispatchAsync(signInTransaction.User.DomainEvents, cancellationToken);

                signInTransaction.User.ClearDomainEvents();
            }

            return signInTransaction.Response;
        }

        private SignInTransactionResult ProcessSignIn(
            User? user,
            string rawPassword,
            DeviceInfo deviceInfo,
            IpAddress ipAddress,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var passwordResult = _userPasswordAttemptService.Process(user, rawPassword, now);

            if (passwordResult.IsFailure)
            {
                return SignInTransactionResult.Failure(user, passwordResult.Errors);
            }

            if (user is null)
            {
                throw ApplicationDataInconsistencyException.Empty<SignInFlowCoordinator>(
                    nameof(user),
                    OperationType.Read,
                    "Password verification succeeded for a missing user."
                );
            }

            var accessResult = _accessService.CheckUserAccess(user, now);

            if (accessResult.OperationResult.IsFailure)
            {
                if (accessResult.Details is NoAccessDetails<Guid>)
                {
                    return SignInTransactionResult.Failure(user, accessResult.OperationResult.Errors);
                }

                var response = AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.Denied(
                    accessResult.OperationResult.Errors,
                    accessResult.Details
                );

                return SignInTransactionResult.WithResponse(user, response);
            }

            var loginSuccess = user.LoginSuccess(deviceInfo, ipAddress, now);

            if (loginSuccess.IsFailure)
            {
                return SignInTransactionResult.Failure(user, loginSuccess.Errors);
            }

            var userTokens = _tokenService.CreateUserSession(user, now, cancellationToken, ipAddress, deviceInfo);

            if (userTokens.IsFailure)
            {
                throw ApplicationInvalidOperationException.UnexpectedResult<SignInFlowCoordinator>(
                    nameof(userTokens),
                    OperationType.Create,
                    "Session creation failed after successful login validation.",
                    new Dictionary<string, object>
                    {
                        ["UserId"] = user.Id.Value,
                        ["ErrorCodes"] = userTokens.Errors
                            .Select(error => error.Code)
                            .ToArray()
                    }
                );
            }

            var loginDetails = SuccessfulLogin.Create(
                user.Id,
                user.Role,
                userTokens.Value.AccessToken,
                userTokens.Value.UserRefreshToken.RefreshToken.Value
            );

            var successfulResponse = AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.Success(loginDetails);

            return SignInTransactionResult.WithResponse(user, successfulResponse);
        }

        private void LogSignInResult(Login login, SignInTransactionResult transaction)
        {
            var response = transaction.Response;
            var userId = transaction.User?.Id.Value;

            if (response.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in did not create a session. LoginType: {LoginType}, " +
                    "UserId: {UserId}, ErrorCodes: {ErrorCodes}.",
                    login.Type,
                    userId,
                    string.Join(", ", response.Errors.Select(error => error.Code).Distinct())
                );

                return;
            }

            switch (response.Value)
            {
                case AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.SuccessResponse:
                    _logger.LogInformation(
                        "Sign-in session created. LoginType: {LoginType}, UserId: {UserId}.",
                        login.Type,
                        userId
                    );
                    break;

                case AccessAwareResponse<Guid, SuccessfulLogin<Guid>>.DeniedResponse denied:
                    _logger.LogInformation(
                        "Sign-in access denied. LoginType: {LoginType}, UserId: {UserId}, " +
                        "DetailsType: {DetailsType}, ErrorCodes: {ErrorCodes}.",
                        login.Type,
                        userId,
                        denied.Details.GetType().Name,
                        string.Join(", ", denied.Errors.Select(error => error.Code).Distinct())
                    );
                    break;

                default:
                    throw ApplicationInvalidOperationException.UnsupportedValue<SignInFlowCoordinator>(
                        nameof(response),
                        OperationType.Read,
                        "Unexpected sign-in response type."
                    );
            }
        }
    }
}
