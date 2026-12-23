using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;
using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Interfaces;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.WithPhone
{
    /// <summary>
    /// Обробляє початок відновлення пароля за номером телефону.
    ///
    /// (Handles password reset initiation by phone number.)
    /// </summary>
    /// <remarks>
    /// Доменні значення створюються до виклику спільного координатора. У разі невдачі очікувані помилки
    /// повертаються через Result.
    ///
    /// (Domain values are created before invoking the shared coordinator. Expected failures are returned
    /// through Result.)
    /// </remarks>
    internal class RequestPasswordResetWithPhoneCommandHandler
        : IRequestHandler<RequestPasswordResetWithPhoneCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly IRequestPasswordResetCoordinator _requestPasswordResetCoordinator;
        private readonly ILogger<RequestPasswordResetWithPhoneCommandHandler> _logger;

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
        public RequestPasswordResetWithPhoneCommandHandler(
            IRequestPasswordResetCoordinator requestPasswordResetCoordinator,
            ILogger<RequestPasswordResetWithPhoneCommandHandler> logger)
        {
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє код країни та національний номер, формує доменний логін і передає його координатору.
        ///
        /// (Validates the country code and national number, builds the domain login, and passes it to the
        /// coordinator.)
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
        /// У разі успіху повертає токен сценарію та крок введення коду підтвердження.
        ///
        /// (On success, returns the flow token and the confirmation code entry step.)
        /// </remarks>
        public async Task<Result<RequestPasswordResetResponse>> Handle(
            RequestPasswordResetWithPhoneCommand command,
            CancellationToken cancellationToken = default)
        {
            var countryCodeResult = PhoneCountryCode.Create(command.CountryCode);

            if (countryCodeResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected during phone country code validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", countryCodeResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RequestPasswordResetResponse>.Failure(countryCodeResult.Errors);
            }

            var nationalNumberResult = PhoneNationalNumber.Create(command.PhoneNumber);

            if (nationalNumberResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected during phone national number validation. " +
                    "ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", nationalNumberResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RequestPasswordResetResponse>.Failure(nationalNumberResult.Errors);
            }

            var phoneResult = Phone.Create(countryCodeResult.Value, nationalNumberResult.Value);

            if (phoneResult.IsFailure)
            {
                _logger.LogInformation(
                    "Password reset request rejected during phone number validation. ErrorCodes: {ErrorCodes}.",
                    string.Join(", ", phoneResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<RequestPasswordResetResponse>.Failure(phoneResult.Errors);
            }

            var login = Login.From(phoneResult.Value);

            var flowResult = await _requestPasswordResetCoordinator.ProcessAsync(login, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<RequestPasswordResetResponse>.Failure(flowResult.Errors);
            }

            return Result<RequestPasswordResetResponse>.Success(
                new RequestPasswordResetResponse(
                    PasswordResetNextStep.Phone,
                    flowResult.Value.PasswordResetFlowToken.Value
                )
            );
        }
    }
}
