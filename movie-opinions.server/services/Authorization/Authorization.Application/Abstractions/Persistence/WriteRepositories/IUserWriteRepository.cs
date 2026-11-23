using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Users.Aggregate;

namespace Authorization.Application.Abstractions.Persistence.WriteRepositories
{
    /// <summary>
    /// Надає доступ до облікових записів для сценаріїв зміни стану.
    ///
    /// (Provides access to user accounts for state-changing use cases.)
    /// </summary>
    public interface IUserWriteRepository
    {
        /// <summary>
        /// Перевіряє наявність облікового запису із заданим доменним логіном.
        ///
        /// (Checks whether an account exists for the supplied domain login.)
        /// </summary>
        Task<bool> ExistsByLoginAsync(
            Login login,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Зберігає новий обліковий запис користувача в поточній транзакції.
        ///
        /// (Persists a new user account in the current transaction.)
        /// </summary>
        /// <remarks>
        /// Пов’язані зміни агрегату зберігаються окремими обробниками в тій самій транзакції.
        ///
        /// (Related aggregate changes are persisted by separate handlers in the same transaction.)
        /// </remarks>
        Task CreateUserAsync(
            User entity,
            CancellationToken cancellationToken = default);
    }
}
