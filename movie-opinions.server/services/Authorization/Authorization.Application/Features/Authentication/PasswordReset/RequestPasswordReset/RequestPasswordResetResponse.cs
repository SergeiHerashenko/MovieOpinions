using Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset.Enums;

namespace Authorization.Application.Features.Authentication.PasswordReset.RequestPasswordReset
{
    /// <summary>
    /// Містить наступний крок клієнта та ідентифікатор створеного запиту на відновлення пароля.
    ///
    /// (Contains the next step and identifier of a created password reset request.)
    /// </summary>
    /// <remarks>
    /// На етапі ініціації клієнту повертається лише ідентифікатор запису, а не секретний токен сценарію.
    ///
    /// (At initiation, the client receives only the record identifier, not the secret flow token.)
    /// </remarks>
    public class RequestPasswordResetResponse
    {
        /// <summary>
        /// Наступний крок клієнта залежно від каналу підтвердження.
        ///
        /// (The client next step based on the confirmation channel.)
        /// </summary>
        public PasswordResetNextStep NextStep { get; }

        /// <summary>
        /// Ідентифікатор створеного запиту на відновлення пароля.
        ///
        /// (The identifier of the created password reset request.)
        /// </summary>
        public Guid ResetPasswordId { get; }

        /// <summary>
        /// Створює відповідь про початок відновлення пароля.
        ///
        /// (Creates the password reset initiation response.)
        /// </summary>
        /// <param name="nextStep">
        /// Наступний крок клієнта.
        ///
        /// (The client next step.)
        /// </param>
        /// <param name="resetPasswordId">
        /// Ідентифікатор створеного запиту.
        ///
        /// (The created request identifier.)
        /// </param>
        public RequestPasswordResetResponse(PasswordResetNextStep nextStep, Guid resetPasswordId)
        {
            NextStep = nextStep;
            ResetPasswordId = resetPasswordId;
        }
    }
}
