using Authorization.Application.Features.Registration.StartRegistration.Enums;
using Authorization.Application.Features.Registration.StartRegistration.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Обробляє команду початку реєстрації через електронну пошту
    /// і передає доменний логін спільному координатору.
    ///
    /// (Handles a registration-start command using email
    /// and passes the domain login to the shared coordinator.)
    /// </summary>
    internal class StartRegistrationWithEmailCommandHandler
        : IRequestHandler<StartRegistrationWithEmailCommand, Result<StartRegistrationResponse>>
    {
        private readonly IStartRegistrationFlowCoordinator _startRegistrationFlowCoordinator;
        private readonly ILogger<StartRegistrationWithEmailCommandHandler> _logger;

        /// <summary>
        /// Приймає спільний координатор реєстрації та журнал діагностики.
        ///
        /// (Accepts the shared registration coordinator and diagnostics logger.)
        /// </summary>
        /// <param name="startRegistrationFlowCoordinator">
        /// Координатор спільного сценарію початку реєстрації.
        ///
        /// (The shared registration-start workflow coordinator.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        public StartRegistrationWithEmailCommandHandler(
            IStartRegistrationFlowCoordinator startRegistrationFlowCoordinator,
            ILogger<StartRegistrationWithEmailCommandHandler> logger)
        {
            _startRegistrationFlowCoordinator = startRegistrationFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Створює доменне значення Email і Login, після чого запускає спільний сценарій реєстрації.
        ///
        /// (Creates the domain Email and Login values, then starts the shared registration workflow.)
        /// </summary>
        /// <param name="command">
        /// Команда початку реєстрації.
        ///
        /// (The registration-start command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь із токеном і кроком EmailConfirmation або очікувані помилки.
        ///
        /// (The response with the token and EmailConfirmation step, or expected errors.)
        /// </returns>
        public async Task<Result<StartRegistrationResponse>> Handle(
            StartRegistrationWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Email",
                    string.Join(", ", emailResult.Errors.Select(error => error.Code).Distinct())
                );

                return Result<StartRegistrationResponse>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _startRegistrationFlowCoordinator.ProcessAsync(
                login,
                command.Password,
                cancellationToken
            );

            if (flowResult.IsFailure)
            {
                return Result<StartRegistrationResponse>.Failure(flowResult.Errors);
            }

            return Result<StartRegistrationResponse>.Success(
                StartRegistrationResponse.Create(
                    StartRegistrationNextStep.EmailConfirmation,
                    flowResult.Value.RegistrationFlowToken.Value
                )
            );
        }
    }
}
