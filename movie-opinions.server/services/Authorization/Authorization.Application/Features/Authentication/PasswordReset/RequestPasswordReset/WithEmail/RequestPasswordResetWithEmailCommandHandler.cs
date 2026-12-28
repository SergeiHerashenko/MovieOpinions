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
    /// Обробляє початок відновлення пароля за допомогою електронної пошти.
    ///
    /// (Handles password reset initiation using email.)
    /// </summary>
    /// <remarks>
    /// Перевіряє вхідні дані, делегує створення запиту спільному координатору та повертає наступний крок і
    /// ідентифікатор запиту без токена сценарію.
    ///
    /// (Validates the input, delegates request creation to the shared coordinator, and returns the next step
    /// and request identifier without the flow token.)
    /// </remarks>
    internal class RequestPasswordResetWithEmailCommandHandler
        : IRequestHandler<RequestPasswordResetWithEmailCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly IRequestPasswordResetCoordinator _requestPasswordResetCoordinator;
        private readonly ILogger<RequestPasswordResetWithEmailCommandHandler> _logger;

        /// <summary>
        /// Приймає координатор сценарію та журнал діагностики.
        ///
        /// (Accepts the workflow coordinator and diagnostic logger.)
        /// </summary>
        /// <param name="requestPasswordResetCoordinator">
        /// Координатор спільного сценарію початку відновлення пароля.
        ///
        /// (The coordinator for the shared password reset initiation workflow.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностики сценарію.
        ///
        /// (The workflow diagnostic logger.)
        /// </param>
        public RequestPasswordResetWithEmailCommandHandler(
            IRequestPasswordResetCoordinator requestPasswordResetCoordinator,
            ILogger<RequestPasswordResetWithEmailCommandHandler> logger)
        {
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє адресу електронної пошти та ініціює відновлення пароля.
        ///
        /// (Validates the email login and initiates password reset.)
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
        /// Наступний крок та ідентифікатор створеного запиту або очікувані помилки.
        ///
        /// (The next step and created request identifier, or expected errors.)
        /// </returns>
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
                    flowResult.Value.Id.Value
                )
            );
        }
    }
}
