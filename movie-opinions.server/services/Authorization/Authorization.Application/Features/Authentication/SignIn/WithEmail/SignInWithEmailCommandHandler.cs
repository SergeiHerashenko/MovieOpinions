using Authorization.Application.Common.Models;
using Authorization.Application.Features.Authentication.SignIn.Interfaces;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Common.ValueObjects.EmailUser;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Features.Authentication.SignIn.WithEmail
{
    /// <summary>
    /// Підготовлює логін через електронну адресу та делегує вхід координатору.
    ///
    /// (Prepares a login using the email address and delegates sign-in to the
    /// coordinator.)
    /// </summary>
    internal class SignInWithEmailCommandHandler
        : IRequestHandler<SignInWithEmailCommand, Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>>
    {
        private readonly ISignInFlowCoordinator _signInFlowCoordinator;
        private readonly ILogger<SignInWithEmailCommandHandler> _logger;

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
        public SignInWithEmailCommandHandler(
            ISignInFlowCoordinator signInFlowCoordinator,
            ILogger<SignInWithEmailCommandHandler> logger)
        {
            _signInFlowCoordinator = signInFlowCoordinator;
            _logger = logger;
        }

        /// <summary>
        /// Перевіряє електронну адресу та запускає спільний сценарій входу.
        ///
        /// (Validates the email address and runs the common sign-in workflow.)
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
            SignInWithEmailCommand command,
            CancellationToken cancellationToken = default)
        {
            var emailResult = Email.Create(command.Email);

            if (emailResult.IsFailure)
            {
                _logger.LogInformation(
                    "Sign-in request rejected during login validation. " +
                    "LoginType: {LoginType}, ErrorCodes: {ErrorCodes}.",
                    "Email",
                    string.Join(", ", emailResult.Errors
                        .Select(error => error.Code)
                        .Distinct()
                    )
                );

                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(emailResult.Errors);
            }

            var login = Login.From(emailResult.Value);

            var flowResult = await _signInFlowCoordinator.ProcessAsync(login, command.Password, cancellationToken);

            if (flowResult.IsFailure)
            {
                return Result<AccessAwareResponse<Guid, SuccessfulLogin<Guid>>>.Failure(flowResult.Errors);
            }

            return flowResult;
        }
    }
}
