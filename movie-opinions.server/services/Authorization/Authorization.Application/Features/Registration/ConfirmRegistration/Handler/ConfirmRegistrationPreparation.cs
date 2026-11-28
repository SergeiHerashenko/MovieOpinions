using Authorization.Application.Abstractions.Clock;
using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Abstractions.Services;
using Authorization.Application.Contracts.Verification;
using Authorization.Application.Features.Registration.ConfirmRegistration.Errors;
using Authorization.Application.Features.Registration.ConfirmRegistration.Handler.Models;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.UsersPendingRegistration.Errors;
using Authorization.Domain.UsersPendingRegistration.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.ConfirmRegistration.Handler
{
    /// <summary>
    /// Перевіряє дані підтвердження та готує користувача й авторизаційну сесію.
    ///
    /// (Verifies confirmation data and prepares the user and authorization session.)
    /// </summary>
    public sealed class ConfirmRegistrationPreparation
    {
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IClock _clock;
        private readonly IVerificationSender _verificationSender;
        private readonly ITokenService _tokenService;
        private readonly ILogger<ConfirmRegistrationPreparation> _logger;

        /// <summary>
        /// Приймає читальний репозиторій, годинник, сервіс перевірки та сервіс підготовки сесії.
        ///
        /// (Accepts the read repository, clock, verification sender, and session preparation service.)
        /// </summary>
        public ConfirmRegistrationPreparation(
            IUserPendingRegistrationReadRepository userPendingRegistrationReadRepository,
            IClock clock,
            IVerificationSender verificationSender,
            ITokenService tokenService,
            ILogger<ConfirmRegistrationPreparation> logger)
        {
            _userPendingRegistrationReadRepository = userPendingRegistrationReadRepository;
            _clock = clock;
            _verificationSender = verificationSender;
            _tokenService = tokenService;
            _logger = logger;
        }

        /// <summary>
        /// Читає реєстрацію, відхиляє прострочений потік, перевіряє код і готує користувача та токени в пам’яті.
        ///
        /// (Reads the registration, rejects an expired flow, verifies the code, and prepares the user and tokens in
        /// memory.)
        /// </summary>
        /// <remarks>
        /// Отримана реєстрація є попереднім знімком. Перехід у Processing і фінальне підтвердження потребують
        /// повторного читання під блокуванням у хендлері.
        ///
        /// (The loaded registration is a preliminary snapshot. Claiming Processing and final confirmation require
        /// fresh locked reads in the handler.)
        /// </remarks>
        /// <returns>
        /// Підготовлені дані або очікувані помилки пошуку, строку дії, перевірки чи створення сесії.
        ///
        /// (Prepared data or expected lookup, expiration, verification, or session-creation errors.)
        /// </returns>
        public async Task<Result<ConfirmRegistrationPreparationResult>> PrepareAsync(
            RegistrationFlowToken registrationFlowToken,
            string verificationCode,
            CancellationToken cancellationToken = default)
        {
            var pendingRegistration = await _userPendingRegistrationReadRepository.GetByFlowTokenAsync(
                registrationFlowToken,
                cancellationToken
            );

            if (pendingRegistration is null)
            {
                return Result<ConfirmRegistrationPreparationResult>.Failure(
                    ConfirmRegistrationErrors.NotFoundToken<ConfirmRegistrationPreparation>()
                );
            }

            if (pendingRegistration.IsExpired(_clock.UtcNow))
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

            var verificationResult = await _verificationSender.VerifyCodeAsync(
                verificationCommand,
                cancellationToken
            );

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

            var newUser = User.Create(
                pendingRegistration.Login,
                pendingRegistration.Password,
                _clock.UtcNow
            );

            var sessionResult = _tokenService.CreateUserSession(
                newUser,
                cancellationToken
            );

            if (sessionResult.IsFailure)
            {
                return Result<ConfirmRegistrationPreparationResult>.Failure(sessionResult.Errors);
            }

            var result = new ConfirmRegistrationPreparationResult(
                pendingRegistration,
                newUser,
                sessionResult.Value
            );

            return Result<ConfirmRegistrationPreparationResult>.Success(result);
        }
    }
}
