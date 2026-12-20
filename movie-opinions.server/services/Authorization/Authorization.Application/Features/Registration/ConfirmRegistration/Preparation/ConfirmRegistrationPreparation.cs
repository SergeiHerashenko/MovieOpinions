using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Contracts.Verification;
using Authorization.Application.Features.Registration.ConfirmRegistration.Errors;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration.Errors;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Preparation
{
    internal sealed class ConfirmRegistrationPreparation
    {
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IVerificationSender _verificationSender;
        private readonly ITokenService _tokenService;
        private readonly ILogger<ConfirmRegistrationPreparation> _logger;

        public ConfirmRegistrationPreparation(
            IUserPendingRegistrationReadRepository userPendingRegistrationReadRepository,
            IVerificationSender verificationSender,
            ITokenService tokenService,
            ILogger<ConfirmRegistrationPreparation> logger)
        {
            _userPendingRegistrationReadRepository = userPendingRegistrationReadRepository;
            _verificationSender = verificationSender;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<Result<ConfirmRegistrationPreparationResult>> PrepareAsync(
            RegistrationFlowToken registrationFlowToken,
            string verificationCode,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var pendingRegistration = await _userPendingRegistrationReadRepository.GetActiveByFlowTokenAsync(
                registrationFlowToken,
                cancellationToken
            );

            if (pendingRegistration is null)
            {
                return Result<ConfirmRegistrationPreparationResult>.Failure(
                    ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationPreparation>()
                );
            }

            if (pendingRegistration.IsExpired(now))
            {
                return Result<ConfirmRegistrationPreparationResult>.Failure(
                    PendingRegistrationErrors.ExpiredRegistration<ConfirmRegistrationPreparation>()
                );
            }

            var verificationCommand = VerificationRequest.Create(
                pendingRegistration.Id,
                VerificationType.ConfirmRegistration,
                verificationCode
            );

            var verificationResult = await _verificationSender.VerifyCodeAsync(verificationCommand, cancellationToken);

            if (verificationResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration verification did not succeed. PendingRegistrationId: {PendingRegistrationId}, " +
                    "ErrorCodes: {ErrorCodes}.",
                    pendingRegistration.Id.Value,
                    string.Join(", ", verificationResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<ConfirmRegistrationPreparationResult>.Failure(verificationResult.Errors);
            }

            var newUser = User.Create(pendingRegistration.Login, pendingRegistration.Password, now);

            var sessionResult = _tokenService.CreateUserSession(newUser, now, cancellationToken);

            if (sessionResult.IsFailure)
            {
                return Result<ConfirmRegistrationPreparationResult>.Failure(sessionResult.Errors);
            }

            var result = new ConfirmRegistrationPreparationResult(pendingRegistration, newUser, sessionResult.Value);

            return Result<ConfirmRegistrationPreparationResult>.Success(result);
        }
    }
}
