using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Entities.UsersDeletion.Errors;
using Authorization.Domain.Users.Errors;

namespace Authorization.Application.Services.Access.Step
{
    /// <summary>
    /// Перевіряє видалення облікового запису та за потреби завершує його остаточно.
    ///
    /// (Checks account deletion and finalizes it when required.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір перевірок доступу.
    ///
    /// (The workflow marker selecting the access-check steps.)
    /// </typeparam>
    public class DeletionCheck<TMarker> : IAccessStep<TMarker>
    {
        /// <summary>
        /// Пріоритет перевірки видалення: 2.
        ///
        /// (The deletion-check priority: 2.)
        /// </summary>
        public int Priority => 2;

        /// <summary>
        /// Перевіряє стан видалення та формує відповідний варіант відмови у вході.
        ///
        /// (Checks the deletion state and builds the corresponding sign-in denial variant.)
        /// </summary>
        /// <remarks>
        /// TryFinalizeDeletion визначає зміну під час цього виклику, а IsPermanentlyDeleted визначає фактичний
        /// остаточний стан. Повторна перевірка вже остаточного видалення не позначає нових змін.
        ///
        /// (TryFinalizeDeletion identifies a change made by this call, while IsPermanentlyDeleted identifies the actual
        /// final state. Rechecking an already finalized deletion does not report new changes.)
        /// </remarks>
        /// <param name="user">
        /// Завантажений агрегат користувача.
        ///
        /// (The loaded user aggregate.)
        /// </param>
        /// <param name="now">
        /// Спільний для кроків час перевірки доступу.
        ///
        /// (The access-check timestamp shared by the steps.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Дозвіл для невидаленого користувача або результат із деталями видалення й ознакою змін.
        ///
        /// (An approval for a non-deleted user, or a result with deletion details and the change flag.)
        /// </returns>
        public Task<AccessCheckResult> ExecuteAsync(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            if (!user.IsDeleted)
            {
                return Task.FromResult(AccessCheckResult.Allowed());
            }

            var userChanged = user.TryFinalizeDeletion(now);

            var deletion = user.GetDeletion();

            if (deletion.IsFailure)
            {
                return Task.FromResult(AccessCheckResult.Failure(deletion.Errors));
            }

            if (deletion.Value.IsPermanentlyDeleted)
            {
                var permanentlyDeleteResult = PermanentlyDeletedUserLogin.Create(user.Id);

                if (userChanged)
                {
                    return Task.FromResult(AccessCheckResult.DeniedWithChanges(
                        UserDeletionErrors.RestorationPeriodExpired<DeletionCheck<TMarker>>(),
                        permanentlyDeleteResult)
                    );
                }

                return Task.FromResult(AccessCheckResult.Denied(
                    UserDeletionErrors.RestorationPeriodExpired<DeletionCheck<TMarker>>(),
                    permanentlyDeleteResult)
                );
            }

            var deletionResult = DeletedUserLogin.Create(
                user.Id,
                deletion.Value.RestoreUntil
            );

            return Task.FromResult(AccessCheckResult.Denied(
                UserErrors.UserDeleted<DeletionCheck<TMarker>>(),
                deletionResult)
            );
        }
    }
}
