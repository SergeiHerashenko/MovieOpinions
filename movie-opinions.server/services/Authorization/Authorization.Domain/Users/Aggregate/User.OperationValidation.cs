using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Перевіряє, що час операції не передує CreatedAt, UpdatedAt та LastLoginAt,
        /// якщо відповідні значення задані. Рівність дозволена.
        ///
        /// (Checks that the operation time is not earlier than CreatedAt, UpdatedAt, or
        /// LastLoginAt when those values exist. Equality is allowed.)
        /// </summary>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        /// <exception cref="DomainDataInconsistencyException">
        /// Час операції передує хоча б одній збереженій часовій межі.
        ///
        /// (The operation time precedes at least one persisted time boundary.)
        /// </exception>
        private void EnsureValidOperationTimestamp(DateTimeOffset now)
        {
            DomainGuard.AgainstEarlierThan<User>(
                OperationType.Update,
                (now, nameof(now)),
                (CreatedAt, nameof(CreatedAt))
            );

            if (UpdatedAt is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Update,
                    (now, nameof(now)),
                    (UpdatedAt.Value, nameof(UpdatedAt))
                );
            }

            if (LastLoginAt is not null)
            {
                DomainGuard.AgainstEarlierThan<User>(
                    OperationType.Update,
                    (now, nameof(now)),
                    (LastLoginAt.Value, nameof(LastLoginAt))
                );
            }
        }
    }
}
