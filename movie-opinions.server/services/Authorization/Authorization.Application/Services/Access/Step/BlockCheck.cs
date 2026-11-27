using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Features.Authentication.SignIn.Response;
using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.Errors;

namespace Authorization.Application.Services.Access.Step
{
    /// <summary>
    /// Перевіряє бан користувача та завершує прострочену сесію через доменну операцію.
    ///
    /// (Checks the user ban and completes an elapsed session through the domain operation.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір перевірок доступу.
    ///
    /// (The workflow marker selecting the access-check steps.)
    /// </typeparam>
    public class BlockCheck<TMarker> : IAccessStep<TMarker>
    {
        /// <summary>
        /// Пріоритет перевірки бану: 1.
        ///
        /// (The ban-check priority: 1.)
        /// </summary>
        public int Priority => 1;

        /// <summary>
        /// Повертає відмову для чинного бану або завершує прострочену сесію доменним методом.
        ///
        /// (Returns a denial for an active ban or completes an elapsed session through the domain method.)
        /// </summary>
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
        /// Дозвіл, відмова з деталями бану або доменна помилка; результат вказує на виконані зміни.
        ///
        /// (An approval, a denial with ban details, or a domain error; the result indicates any changes made.)
        /// </returns>
        public Task<AccessCheckResult> ExecuteAsync(
            User user,
            DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var banSession = user.RestrictionSessions
                .FirstOrDefault(x => x.RestrictionType == RestrictionType.Ban);

            if (banSession is null)
            {
                return Task.FromResult(AccessCheckResult.Allowed());
            }

            if (!banSession.IsActive(now))
            {
                var revokeSessionResult = user.RevokeRestrictionSession(
                    banSession.RestrictionType,
                    now
                );

                if (revokeSessionResult.IsFailure)
                {
                    return Task.FromResult(AccessCheckResult.Failure(revokeSessionResult.Errors));
                }

                return Task.FromResult(AccessCheckResult.AllowedWithChanges());
            }

            var restrictions = user.Restrictions
                .Where(x => x.RestrictionType == banSession.RestrictionType)
                .ToArray();

            var result = BannedLogin.Create(
                user.Id,
                restrictions,
                banSession.GetRemainingTime(now)
            );

            return Task.FromResult(AccessCheckResult.Denied(
                UserErrors.UserBlocked<BlockCheck<TMarker>>(),
                result)
            );
        }
    }
}
