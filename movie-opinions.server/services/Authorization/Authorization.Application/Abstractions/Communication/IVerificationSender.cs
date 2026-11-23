using Authorization.Application.Contracts.Verification;
using Authorization.Domain.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає перевірку значення підтвердження через зовнішній сервіс.
    ///
    /// (Defines verification of a confirmation value through an external service.)
    /// </summary>
    public interface IVerificationSender
    {
        /// <summary>
        /// Перевіряє код для вказаного об’єкта та призначення перевірки.
        ///
        /// (Checks a code for the specified reference and verification purpose.)
        /// </summary>
        /// <remarks>
        /// У поточному флоу це перевірка правильності коду без позначення його використаним.
        ///
        /// (In the current flow, this checks code validity without marking the code as used.)
        /// </remarks>
        /// <returns>
        /// Успіх для правильного коду або очікувана відмова перевірки чи звернення до сервісу.
        ///
        /// (Success for a valid code, or an expected verification or service-call failure.)
        /// </returns>
        Task<Result> VerifyCodeAsync<TId>(
            VerificationRequest<TId> verificationCommand,
            CancellationToken cancellationToken = default);
    }
}
