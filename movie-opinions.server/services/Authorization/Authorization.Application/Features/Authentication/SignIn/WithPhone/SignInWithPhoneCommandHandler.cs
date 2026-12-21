using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Application.Features.Authentication.SignIn.WithEmail;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    internal class SignInWithPhoneCommandHandler
        : IRequestHandler<SignInWithPhoneCommand, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        private readonly ISignInFlowCoordinator _signInFlowCoordinator;
        private readonly ILogger<SignInWithEmailCommandHandler> _logger;

        public SignInWithPhoneCommandHandler(
            ISignInFlowCoordinator signInFlowCoordinator,
            ILogger<SignInWithEmailCommandHandler> logger)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
            _logger = logger;
        }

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
