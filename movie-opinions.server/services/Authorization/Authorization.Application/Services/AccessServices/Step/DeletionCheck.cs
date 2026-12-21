using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;

namespace Authorization.Application.Services.AccessServices.Step
{
    /// <summary>
    /// Перевіряє стан видалення акаунту та за потреби фіналізує його.
    ///
    /// (Checks account deletion state and finalizes it when eligible.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір кроків.
    ///
    /// (The workflow marker selecting the step set.)
    /// </typeparam>
    internal sealed class DeletionCheck<TMarker> : IAccessStep<TMarker>
    {
        /// <summary>
        /// Пріоритет перевірки видалення перед перевіркою бану.
        ///
        /// (Deletion-check priority before the ban check.)
        /// </summary>
        public int Priority => 1;

        /// <summary>
        /// Дозволяє доступ без видалення або формує деталі відмови.
        ///
        /// (Allows access without deletion or builds denial details.)
        /// </summary>
        /// <param name="user">
        /// Агрегат користувача.
        ///
        /// (The user aggregate.)
        /// </param>
        /// <param name="now">
        /// Час поточної операції.
        ///
        /// (The current operation time.)
        /// </param>
        /// <returns>
        /// Дозвіл або відмова з даними видалення.
        ///
        /// (Permission or denial with deletion details.)
        /// </returns>
        /// <remarks>
        /// Строк відновлення перевіряє домен. За успішної фіналізації агрегат
        /// записує зміни та доменну подію.
        ///
        /// (The domain checks restoration eligibility. Successful finalization
        /// records aggregate changes and a domain event.)
        /// </remarks>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Запис видалення не знайдено під час його фіналізації після читання.
        ///
        /// (The deletion record is missing during finalization after being
        /// read.)
        /// </exception>
        public AccessCheckResult<Guid> Execute(User user, DateTimeOffset now)
        {
            var deletionResult = user.GetDeletion();

            // GetDeletion повертає Failure за відсутності запису видалення.
            // (GetDeletion returns Failure when the deletion record is absent.)
            if (deletionResult.IsFailure)
            {
                return AccessCheckResult<Guid>.Allowed();
            }

            var deletion = deletionResult.Value;

            if (!deletion.IsPermanentlyDeleted)
            {
                var finalizeResult = user.TryFinalizeDeletion(now);

                if (finalizeResult.IsFailure)
                {
                    var deletionNotFound = finalizeResult.Errors.Any(error =>
                        error.Code == DomainErrorCodes.UserDeletion.UserNotDeleted.Value);

                    if (deletionNotFound)
                    {
                        throw ApplicationDataInconsistencyException.Empty<DeletionCheck<TMarker>>(
                            nameof(deletion),
                            OperationType.Read,
                            "The deletion record disappeared during finalization."
                        );
                    }

                    return AccessCheckResult<Guid>.Denied(
                        finalizeResult.Errors,
                        DeletedUserDetails.Create(user.Id, deletion.RestoreUntil)
                    );
                }
            }

            return AccessCheckResult<Guid>.Denied(
                UserDeletionErrors.RestorationPeriodExpired<DeletionCheck<TMarker>>(),
                PermanentlyDeletedUserDetails.Create(user.Id)
            );
        }
    }
}
