using Authorization.Application.Features.Registration.StartRegistration.Enums;
using Authorization.Application.Features.Registration.StartRegistration.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Обробляє команду початку реєстрації через номер телефону і передає доменний логін спільному координатору.
    ///
    /// (Handles a registration-start command using phone number and passes the domain login to the shared coordinator.)
    /// </summary>
    internal class StartRegistrationWithPhoneCommandHandler
        : IRequestHandler<StartRegistrationWithPhoneCommand, Result<StartRegistrationResponse>>
    {
        private readonly IStartRegistrationFlowCoordinator _startRegistrationFlowCoordinator;
        private readonly ILogger<StartRegistrationWithPhoneCommandHandler> _logger;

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
        public StartRegistrationWithPhoneCommandHandler(
            IStartRegistrationFlowCoordinator startRegistrationFlowCoordinator,
            ILogger<StartRegistrationWithPhoneCommandHandler> logger)
        {
            _startRegistrationFlowCoordinator = startRegistrationFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Створює код країни та національний номер, перевіряє їх комбінацію у Phone і запускає спільний сценарій
        /// реєстрації.
        ///
        /// (Creates the country code and national number, validates their combination in Phone, and starts the shared
        /// registration workflow.)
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
        /// Відповідь із токеном і кроком SmsConfirmation або очікувані помилки.
        ///
        /// (The response with the token and SmsConfirmation step, or expected errors.)
        /// </returns>
        public async Task<Result<StartRegistrationResponse>> Handle(
            StartRegistrationWithPhoneCommand command,
            CancellationToken cancellationToken = default)
        {
            var countryCodeResult = PhoneCountryCode.Create(command.CountryCode);

            if (countryCodeResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", countryCodeResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<StartRegistrationResponse>.Failure(countryCodeResult.Errors);
            }

            var nationalNumberResult = PhoneNationalNumber.Create(command.PhoneNumber);

            if (nationalNumberResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", nationalNumberResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<StartRegistrationResponse>.Failure(nationalNumberResult.Errors);
            }

            // Домен також перевіряє код країни й національний номер як єдину комбінацію.
            // The domain also validates the country code and national number as a single combination.
            var phoneResult = Phone.Create(countryCodeResult.Value, nationalNumberResult.Value);

            if (phoneResult.IsFailure)
            {
                _logger.LogInformation(
                    "Registration request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", phoneResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<StartRegistrationResponse>.Failure(phoneResult.Errors);
            }

            var login = Login.From(phoneResult.Value);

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
                    StartRegistrationNextStep.SmsConfirmation,
                    flowResult.Value.RegistrationFlowToken.Value
                )
            );
        }
    }
}
