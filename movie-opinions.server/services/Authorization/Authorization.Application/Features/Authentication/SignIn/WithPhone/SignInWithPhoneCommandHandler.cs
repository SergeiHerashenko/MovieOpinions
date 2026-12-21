using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Підготовлює логін через номер телефону та делегує вхід координатору.
    ///
    /// (Prepares a login using the phone number and delegates sign-in to the
    /// coordinator.)
    /// </summary>
    internal class SignInWithPhoneCommandHandler
        : IRequestHandler<SignInWithPhoneCommand, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        private readonly ISignInFlowCoordinator _signInFlowCoordinator;
        private readonly ILogger<SignInWithPhoneCommandHandler> _logger;

        /// <summary>
        /// Приймає спільний координатор входу та логер.
        ///
        /// (Accepts the common sign-in coordinator and logger.)
        /// </summary>
        /// <param name="signInFlowCoordinator">
        /// Координатор спільного сценарію входу.
        ///
        /// (The common sign-in workflow coordinator.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації.
        ///
        /// (The diagnostics logger.)
        /// </param>
        public SignInWithPhoneCommandHandler(
            ISignInFlowCoordinator signInFlowCoordinator,
            ILogger<SignInWithPhoneCommandHandler> logger)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє номер телефону та запускає спільний сценарій входу.
        ///
        /// (Validates the phone number and runs the common sign-in workflow.)
        /// </summary>
        /// <param name="command">
        /// Команда входу користувача.
        ///
        /// (The user sign-in command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат входу: помилка, успіх із сесією або відмова з деталями.
        ///
        /// (The sign-in result: failure, success with a session, or denial with
        /// details.)
        /// </returns>
        public async Task<Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>> Handle(
            SignInWithPhoneCommand command,
            CancellationToken cancellationToken = default)
        {
            var countryCodeResult = PhoneCountryCode.Create(command.CountryCode);

            if (countryCodeResult.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", countryCodeResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(countryCodeResult.Errors);
            }

            var nationalNumberResult = PhoneNationalNumber.Create(command.PhoneNumber);

            if (nationalNumberResult.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", nationalNumberResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(nationalNumberResult.Errors);
            }

            var phoneResult = Phone.Create(countryCodeResult.Value, nationalNumberResult.Value);

            if (!phoneResult.IsSuccess)
            {
                _logger.LogInformation(
                    "Sign-in request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Phone",
                    string.Join(", ", phoneResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(phoneResult.Errors);
            }

            var login = Login.From(phoneResult.Value);

            var flowResult = await _signInFlowCoordinator.ProcessAsync(login, command.Password, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(flowResult.Errors);
            }

            return flowResult;
        }
    }
}
