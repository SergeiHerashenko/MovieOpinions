using Authorization.Application.Abstractions.Communication;
using Authorization.Application.Abstractions.Persistence.ReadRepositories;
using Authorization.Application.Contracts.Verification;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds;
using Authorization.Domain.Users.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.ConfirmPasswordResetRequest.Preparation
{
    /// <summary>
    /// Готує підтвердження запиту на відновлення пароля шляхом перевірки його чинності та зовнішнього коду.
    ///
    /// (Prepares password reset request confirmation by checking request activity and the external
    /// verification code.)
    /// </summary>
    /// <remarks>
    /// Виконується до відкриття транзакції, без блокування агрегату та без зміни стану доменних сутностей.
    ///
    /// (Runs before opening a transaction, without locking the aggregate or modifying domain entity state.)
    /// </remarks>
    internal sealed class ConfirmPasswordResetRequestPreparation
    {
        private readonly IUserPasswordResetReadRepository _userPasswordResetReadRepository;
        private readonly IVerificationSender _verificationSender;
        private readonly ILogger<ConfirmPasswordResetRequestPreparation> _logger;

        /// <summary>
        /// Приймає репозиторій читання, порт верифікації та журнал діагностики.
        ///
        /// (Accepts the read repository, verification port, and diagnostic logger.)
        /// </summary>
        /// <param name="userPasswordResetReadRepository">
        /// Репозиторій читання запитів на відновлення пароля.
        ///
        /// (The password reset request read repository.)
        /// </param>
        /// <param name="verificationSender">
        /// Порт перевірки коду в сервісі верифікації.
        ///
        /// (The port for verifying a code against the verification service.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики сценарію.
        ///
        /// (The workflow diagnostic logger.)
        /// </param>
        public ConfirmPasswordResetRequestPreparation(
            IUserPasswordResetReadRepository userPasswordResetReadRepository,
            IVerificationSender verificationSender,
            ILogger<ConfirmPasswordResetRequestPreparation> logger)
        {
            _userPasswordResetReadRepository = userPasswordResetReadRepository;
            _verificationSender = verificationSender;
            _logger = logger;
        }

        /// <summary>
        /// Завантажує чинний запит, перевіряє код для його ідентифікатора та повертає ідентифікатор власника
        /// запиту.
        ///
        /// (Loads an active request, verifies the code for its identifier, and returns the request owner
        /// identifier.)
        /// </summary>
        /// <remarks>
        /// Попередня перевірка чинності не замінює повторну перевірку в транзакції перед видачею токена.
        ///
        /// (The preliminary activity check does not replace the transaction-level recheck before issuing the
        /// token.)
        /// </remarks>
        /// <param name="resetPasswordId">
        /// Типізований ідентифікатор запиту на відновлення пароля.
        ///
        /// (The strongly typed password reset request identifier.)
        /// </param>
        /// <param name="verificationCode">
        /// Код, який необхідно перевірити.
        ///
        /// (The code to verify.)
        /// </param>
        /// <param name="now">
        /// Час перевірки, переданий викликачем.
        ///
        /// (The check time supplied by the caller.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Ідентифікатор користувача після успішної верифікації або очікувані помилки.
        ///
        /// (The user identifier after successful verification, or expected errors.)
        /// </returns>
        public async Task<Result<UserId>> PrepareAsync(
            UserPasswordResetId resetPasswordId,
            string verificationCode,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var resetPassword = await _userPasswordResetReadRepository.GetActiveByIdAsync(
                resetPasswordId,
                cancellationToken
            );

            if (resetPassword is null)
            {
                return Result<UserId>.Failure(
                    PasswordResetErrors.NotFoundReset<ConfirmPasswordResetRequestPreparation>()
                );
            }

            if (!resetPassword.IsActive(now))
            {
                return Result<UserId>.Failure(
                    PasswordResetErrors.ExpiredReset<ConfirmPasswordResetRequestPreparation>()
                );
            }

            var verificationCommand = VerificationRequest.Create(
                resetPassword.Id,
                VerificationType.ConfirmResetPassword,
                verificationCode
            );

            var verificationResult = await _verificationSender.VerifyCodeAsync(verificationCommand, cancellationToken);

            if (verificationResult.IsFailure)
            {
                _logger.LogInformation(
                    "Reset password did not succeed. ResetPasswordId: {ResetPasswordId}, " +
                    "ErrorCodes: {ErrorCodes}.",
                    resetPassword.Id.Value,
                    string.Join(", ", verificationResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<UserId>.Failure(verificationResult.Errors);
            }

            return Result<UserId>.Success(resetPassword.UserId);
        }
    }
}
