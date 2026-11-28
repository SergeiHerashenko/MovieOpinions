using Authorization.Application.Features.Registration.StartRegistration.Enums;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.WithEmail
{
    /// <summary>
    /// Обробляє початок реєстрації через email.
    ///
    /// (Handles the start of registration with an email address.)
    /// </summary>
    public class StartRegistrationWithEmailCommandHandler
        : IRequestHandler<StartRegistrationWithEmailCommand, Result<StartRegistrationResponse>>
    {
        private readonly StartRegistrationFlowCoordinator _startRegistrationFlowCoordinator;
        private readonly ILogger<StartRegistrationWithEmailCommandHandler> _logger;

        /// <summary>
        /// Приймає спільний координатор початку реєстрації.
        ///
        /// (Accepts the shared registration-start coordinator.)
        /// </summary>
        public StartRegistrationWithEmailCommandHandler(
            StartRegistrationFlowCoordinator startRegistrationFlowCoordinator,
            ILogger<StartRegistrationWithEmailCommandHandler> logger)
        {
            _startRegistrationFlowCoordinator = startRegistrationFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Створює доменний email-логін і запускає спільний сценарій реєстрації.
        ///
        /// (Creates the domain email login and invokes the shared registration-start flow.)
        /// </summary>
        /// <returns>
        /// Наступний крок і токен потоку або помилки початку реєстрації.
        ///
        /// (The next step and flow token, or registration-start errors.)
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
