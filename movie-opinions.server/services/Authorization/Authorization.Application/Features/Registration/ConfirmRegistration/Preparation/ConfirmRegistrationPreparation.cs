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
    /// <summary>
    /// Підготовлює дані для сценарію підтвердження після початкових перевірок.
    ///
    /// (Prepares registration confirmation data after the initial checks.)
    /// </summary>
    /// <remarks>
    /// Читає незавершену реєстрацію, перевіряє строк дії та код, с
    /// творює агрегат User і підготовлює сесію.
    /// Локальні зміни не зберігаються на цьому етапі.
    ///
    /// (Reads pending registration, checks expiration and the code,
    /// creates the User aggregate, and prepares a session.
    /// Local changes are not persisted at this stage.)
    /// </remarks>
    internal sealed class ConfirmRegistrationPreparation
    {
        private readonly IUserPendingRegistrationReadRepository _userPendingRegistrationReadRepository;
        private readonly IVerificationSender _verificationSender;
        private readonly ITokenService _tokenService;
        private readonly ILogger<ConfirmRegistrationPreparation> _logger;

        /// <summary>
        /// Приймає залежності читання реєстрації, перевірки коду та підготовки сесії.
        ///
        /// (Accepts registration-read, code-verification, and session-preparation dependencies.)
        /// </summary>
        /// <param name="userPendingRegistrationReadRepository">
        /// Репозиторій читання активних незавершених реєстрацій.
        ///
        /// (The active pending-registration read repository.)
        /// </param>
        /// <param name="verificationSender">
        /// Порт перевірки кодів підтвердження.
        ///
        /// (The confirmation-code verification port.)
        /// </param>
        /// <param name="tokenService">
        /// Сервіс підготовки користувацької сесії.
        ///
        /// (The user-session preparation service.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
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

        /// <summary>
        /// Перевіряє активну реєстрацію та готує нового користувача після успішної перевірки коду.
        ///
        /// (Checks active registration and prepares a new user after successful code verification.)
        /// </summary>
        /// <param name="registrationFlowToken">
        /// Токен незавершеної реєстрації.
        ///
        /// (The pending-registration flow token.)
        /// </param>
        /// <param name="verificationCode">
        /// Код підтвердження, наданий користувачем.
        ///
        /// (The user-supplied confirmation code.)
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
        /// Підготовлений контекст з реєстрацією, користувачем і токенами або очікувані помилки.
        ///
        /// (Prepared registration, user, and token data or expected errors.)
        /// </returns>
        /// <remarks>
        /// Підготовка не блокує запис у БД. Ідентичність та допустимість переходу стану повторно перевіряє
        /// транзакційний етап.
        ///
        /// (Preparation does not hold a database record lock. The transactional stage rechecks identity and state
        /// transition eligibility.)
        /// </remarks>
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
