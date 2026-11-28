using Authorization.Application.Features.Registration.StartRegistration.Enums;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using Authorization.Domain.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Registration.StartRegistration.WithPhone
{
    /// <summary>
    /// Обробляє початок реєстрації через телефон.
    ///
    /// (Handles the start of registration with a phone number.)
    /// </summary>
    public class StartRegistrationWithPhoneCommandHandler
        : IRequestHandler<StartRegistrationWithPhoneCommand, Result<StartRegistrationResponse>>
    {
        private readonly StartRegistrationFlowCoordinator _startRegistrationFlowCoordinator;
        private readonly ILogger<StartRegistrationWithPhoneCommandHandler> _logger;

        /// <summary>
        /// Приймає спільний координатор початку реєстрації.
        ///
        /// (Accepts the shared registration-start coordinator.)
        /// </summary>
        public StartRegistrationWithPhoneCommandHandler(
            StartRegistrationFlowCoordinator startRegistrationFlowCoordinator,
            ILogger<StartRegistrationWithPhoneCommandHandler> logger)
        {
            _startRegistrationFlowCoordinator = startRegistrationFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Створює доменний телефонний логін і запускає спільний сценарій реєстрації.
        ///
        /// (Creates the domain phone login and invokes the shared registration-start flow.)
        /// </summary>
        /// <returns>
        /// Крок підтвердження через SMS і токен потоку або помилки початку реєстрації.
        ///
        /// (The SMS confirmation step and flow token, or registration-start errors.)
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
            var phoneResult = Phone.Create(
                countryCodeResult.Value,
                nationalNumberResult.Value
            );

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
