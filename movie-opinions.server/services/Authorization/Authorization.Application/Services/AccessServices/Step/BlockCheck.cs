using Authorization.Application.Abstractions.Services.AccessService;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Users.Aggregate;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.Errors;

namespace Authorization.Application.Services.AccessServices.Step
{
    /// <summary>
    /// Перевіряє бан користувача та завершує прострочену сесію.
    ///
    /// (Checks the user ban and completes an expired session.)
    /// </summary>
    /// <typeparam name="TMarker">
    /// Маркер сценарію, що визначає набір кроків.
    ///
    /// (The workflow marker selecting the step set.)
    /// </typeparam>
    internal sealed class BlockCheck<TMarker> : IAccessStep<TMarker>
    {
        /// <summary>
        /// Пріоритет перевірки бану після перевірки видалення.
        ///
        /// (Ban-check priority after the deletion check.)
        /// </summary>
        public int Priority => 2;

        /// <summary>
        /// Дозволяє доступ без активного бану або повертає його деталі.
        ///
        /// (Allows access without an active ban or returns ban details.)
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
        /// Дозвіл або відмова з деталями активного бану.
        ///
        /// (Permission or denial with active-ban details.)
        /// </returns>
        /// <remarks>
        /// Завершення простроченої сесії виконує агрегат. Викликач зберігає
        /// зафіксовані зміни.
        ///
        /// (The aggregate completes an expired session. The caller persists the
        /// recorded changes.)
        /// </remarks>
        /// <exception cref="ApplicationInvalidOperationException">
        /// Час операції передує створенню сесії бану.
        ///
        /// (The operation time precedes ban-session creation.)
        /// </exception>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не вдалося завершити попередньо завантажену сесію.
        ///
        /// (The previously loaded session could not be completed.)
        /// </exception>
        public AccessCheckResult<Guid> Execute(User user, DateTimeOffset now)
        {
            var banSession = user.RestrictionSessions
                .FirstOrDefault(x => x.RestrictionType == RestrictionType.Ban);

            if (banSession is null)
            {
                return AccessCheckResult<Guid>.Allowed();
            }

            if (now < banSession.CreatedAt)
            {
                throw ApplicationInvalidOperationException.UnsupportedValue<BlockCheck<TMarker>>(
                    nameof(now),
                    OperationType.Read,
                    "The operation time precedes the ban session creation time."
                );
            }

            if (!banSession.IsActive(now))
            {
                var revokeSessionResult = user.RevokeRestrictionSession(banSession.RestrictionType, now);

                if (revokeSessionResult.IsFailure)
                {
                    throw ApplicationDataInconsistencyException.Empty<BlockCheck<TMarker>>(
                        nameof(banSession),
                        OperationType.Delete,
                        "The previously loaded ban session could not be completed.",
                        new Dictionary<string, object>
                        {
                            ["UserId"] = user.Id.Value,
                            ["SessionId"] = banSession.Id.Value,
                            ["ErrorCodes"] = revokeSessionResult.Errors
                                .Select(error => error.Code)
                                .ToArray()
                        }
                    );
                }

                return AccessCheckResult<Guid>.Allowed();
            }

            var restrictions = user.Restrictions
                .Where(x => x.RestrictionType == banSession.RestrictionType);

            var result = BannedUserDetails.Create(user.Id, restrictions, banSession.GetRemainingTime(now));

            return AccessCheckResult<Guid>.Denied(DomainUserErrors.UserBlocked<BlockCheck<TMarker>>(), result);
        }
    }
}
