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
    /// Обробляє початок відновлення пароля за допомогою номера телефону.
    ///
    /// (Handles password reset initiation using phone.)
    /// </summary>
    /// <remarks>
    /// Перевіряє вхідні дані, делегує створення запиту спільному координатору та повертає наступний крок і
    /// ідентифікатор запиту без токена сценарію.
    ///
    /// (Validates the input, delegates request creation to the shared coordinator, and returns the next step
    /// and request identifier without the flow token.)
    /// </remarks>
    internal class RequestPasswordResetWithPhoneCommandHandler
        : IRequestHandler<RequestPasswordResetWithPhoneCommand, Result<RequestPasswordResetResponse>>
    {
        private readonly IRequestPasswordResetCoordinator _requestPasswordResetCoordinator;
        private readonly ILogger<RequestPasswordResetWithPhoneCommandHandler> _logger;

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
        public RequestPasswordResetWithPhoneCommandHandler(
            IRequestPasswordResetCoordinator requestPasswordResetCoordinator,
            ILogger<RequestPasswordResetWithPhoneCommandHandler> logger)
        {
            _requestPasswordResetCoordinator = requestPasswordResetCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє номер телефону та ініціює відновлення пароля.
        ///
        /// (Validates the phone login and initiates password reset.)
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
                    flowResult.Value.Id.Value
                )
            );
        }
    }
}
