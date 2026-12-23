using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithEmail
{
    /// <summary>
    /// Обробляє початок відновлення пароля за електронною поштою.
    ///
    /// (Handles password reset initiation by email address.)
    /// </summary>
    /// <remarks>
    /// Доменні значення створюються до виклику спільного координатора. У разі невдачі очікувані помилки
    /// повертаються через Result.
    ///
    /// (Domain values are created before invoking the shared coordinator. Expected failures are returned
    /// through Result.)
    /// </remarks>
    internal class RequestPasswordResetWithEmailCommandHandler
        : IRequestHandler<RequestPasswordResetWithEmailCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly IRequestPasswordResetCoordinator _requestPasswordResetCoordinator;
        private readonly ILogger<RequestPasswordResetWithEmailCommandHandler> _logger;

        /// <summary>
        /// Ініціалізує обробник команди відновлення пароля.
        ///
        /// (Initializes the password reset command handler.)
        /// </summary>
        /// <param name="requestPasswordResetCoordinator">
        /// Спільний координатор запиту на відновлення пароля.
        ///
        /// (The shared password reset request coordinator.)
        /// </param>
        /// <param name="logger">
        /// Логер діагностики сценарію.
        ///
        /// (The workflow diagnostics logger.)
        /// </param>
        public RequestPasswordResetWithEmailCommandHandler(
            IRequestPasswordResetCoordinator requestPasswordResetCoordinator,
            ILogger<RequestPasswordResetWithEmailCommandHandler> logger)
        {
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє адресу електронної пошти, формує доменний логін і передає його координатору.
        ///
        /// (Validates the email address, builds the domain login, and passes it to the coordinator.)
        /// </summary>
        /// <param name="command">
        /// Команда початку відновлення пароля.
        ///
        /// (The password reset initiation command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Дані успішно розпочатого сценарію або очікувані помилки.
        ///
        /// (The successfully initiated workflow data or expected errors.)
        /// </returns>
        /// <remarks>
        /// У разі успіху повертає токен сценарію та крок перевірки електронної пошти.
        ///
        /// (On success, returns the flow token and the email check step.)
        /// </remarks>
        public async Task<Result<RequestPasswordResetResponse>> Handle(
            RequestPasswordResetWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected during email validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", emailResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RequestPasswordResetResponse>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _requestPasswordResetCoordinator.ProcessAsync(login, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<RequestPasswordResetResponse>.Failure(flowResult.Errors);
            }

            return Result<RequestPasswordResetResponse>.Success(
                new RequestPasswordResetResponse(
                    PasswordResetNextStep.Email,
                    flowResult.Value.PasswordResetFlowToken.Value
                )
            );
        }
    }
}
