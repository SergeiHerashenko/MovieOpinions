using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PhoneUser;
using Authorization.Domain.Results;
using MediatR;

namespace Authorization.Application.Features.Authentication.SignIn.WithPhone
{
    /// <summary>
    /// Перетворює код країни та номер на доменний логін і запускає спільний флоу входу.
    ///
    /// (Converts the country code and phone number to a domain login and invokes the shared sign-in workflow.)
    /// </summary>
    public class SignInWithPhoneCommandHandler : IRequestHandler<SignInWithPhoneCommand, Result<SignInResponse<Guid>>>
    {
        private readonly SignInFlowCoordinator _signInFlowCoordinator;

        /// <summary>
        /// Приймає спільний координатор сценарію входу.
        ///
        /// (Accepts the shared sign-in workflow coordinator.)
        /// </summary>
        /// <param name="signInFlowCoordinator">
        /// Спільний координатор входу за email і телефоном.
        ///
        /// (The shared coordinator for email and phone sign-in.)
        /// </param>
        public SignInWithPhoneCommandHandler(SignInFlowCoordinator signInFlowCoordinator)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
        }

        /// <summary>
        /// Перевіряє доменне представлення логіна й передає команду до спільного координатора входу.
        ///
        /// (Validates the domain login representation and delegates to the shared sign-in coordinator.)
        /// </summary>
        /// <param name="command">
        /// Вхідна команда сценарію.
        ///
        /// (The workflow request command.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Відповідь координатора або помилки створення доменного логіна.
        ///
        /// (The coordinator response or domain login-creation errors.)
        /// </returns>
        public async Task<Result<SignInResponse<Guid>>> Handle(
            SignInWithPhoneCommand command,
            CancellationToken cancellationToken = default)
        {
            var countryCodeResult = PhoneCountryCode.Create(command.CountryCode);

            if (countryCodeResult.IsFailure)
            {
                return Result<SignInResponse<Guid>>.Failure(countryCodeResult.Errors);
            }

            var nationalNumberResult = PhoneNationalNumber.Create(command.PhoneNumber);

            if (nationalNumberResult.IsFailure)
            {
                return Result<SignInResponse<Guid>>.Failure(nationalNumberResult.Errors);
            }

            var phoneResult = Phone.Create(countryCodeResult.Value, nationalNumberResult.Value);

            if (!phoneResult.IsSuccess)
            {
                return Result<SignInResponse<Guid>>.Failure(phoneResult.Errors);
            }

            var login = Login.From(phoneResult.Value);

            var flowResult = await _signInFlowCoordinator.ProcessAsync(
                login,
                command.Password,
                cancellationToken
            );

            if (flowResult.IsFailure)
            {
                return Result<SignInResponse<Guid>>.Failure(flowResult.Errors);
            }

            return flowResult;
        }
    }
}
