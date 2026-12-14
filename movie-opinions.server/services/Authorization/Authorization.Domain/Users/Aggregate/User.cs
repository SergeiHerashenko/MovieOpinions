using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Guard;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.ValueObjects.LoginUser;
using Authorization.Domain.Common.ValueObjects.PasswordUser;
using Authorization.Domain.Users.AggregateChanges.Users;
using Authorization.Domain.Users.DomainEvents;
using Authorization.Domain.Users.Entities.UsersDeletion;
using Authorization.Domain.Users.Entities.UsersPasswordReset;
using Authorization.Domain.Users.Entities.UsersPendingAction;
using Authorization.Domain.Users.Entities.UsersRefreshToken;
using Authorization.Domain.Users.Entities.UsersRestriction;
using Authorization.Domain.Users.Entities.UsersRestrictionSession;
using Authorization.Domain.Users.Enums;
using Authorization.Domain.Users.ValueObjects;

namespace Authorization.Domain.Users.Aggregate
{
    /// <summary>
    /// Корінь агрегату користувача. Керує його станом і змінами
    /// пов’язаних сутностей.
    ///
    /// Під час відновлення колекції дочірніх сутностей передаються
    /// з активними записами.
    ///
    /// (User aggregate root. Manages user state and changes
    /// to its related entities.
    ///
    /// During restoration, child-entity collections are supplied
    /// with active records.)
    /// </summary>
    public partial class User : AggregateRoot<UserId, Guid>
    {
        #region Properties
        /// <summary>
        /// Поточний логін користувача.
        ///
        /// (Current user login.)
        /// </summary>
        public Login Login { get; private set; }

        /// <summary>
        /// Доменне представлення поточного пароля користувача,
        /// що містить його хеш.
        ///
        /// (Domain representation of the user's current password,
        /// containing its hash.)
        /// </summary>
        public Password Password { get; private set; }

        /// <summary>
        /// Поточна роль користувача.
        ///
        /// (Current user role.)
        /// </summary>
        public Role Role { get; private set; }

        /// <summary>
        /// Час останньої фактичної зміни користувача або будь-якої його дочірньої
        /// сутності; null до першого оновлення агрегату.
        ///
        /// (The time of the last actual change to the user or any child entity; null
        /// before the first aggregate update.)
        /// </summary>
        public DateTimeOffset? UpdatedAt { get; private set; }

        /// <summary>
        /// Час останнього успішного входу користувача
        /// або null, якщо успішного входу ще не було.
        ///
        /// (Time of the user's last successful sign-in,
        /// or null if the user has not signed in successfully.)
        /// </summary>
        public DateTimeOffset? LastLoginAt { get; private set; }

        /// <summary>
        /// Лічильник невдалих спроб перевірки пароля користувача.
        ///
        /// (Counter of failed attempts to verify the user's password.)
        /// </summary>
        public int FailedPasswordAttempts { get; private set; }

        /// <summary>
        /// Поточні токени зі статусом Active; їхній строк дії може вже завершитися до
        /// обробки.
        ///
        /// (Current tokens with Active status; their lifetime may have elapsed before
        /// processing.)
        /// </summary>
        private readonly List<UserRefreshToken> _refreshTokens;

        /// <summary>
        /// Колекція refresh-токенів користувача, якими керує агрегат.
        ///
        /// (Collection of user refresh tokens managed by the aggregate.)
        /// </summary>
        public IReadOnlyCollection<UserRefreshToken> RefreshTokens
            => _refreshTokens.AsReadOnly();

        /// <summary>
        /// Поточні сесії обмежень; завершення строку саме по собі не вилучає запис із
        /// колекції.
        ///
        /// (Current restriction sessions; expiration alone does not remove an entry from
        /// the collection.)
        /// </summary>
        private readonly List<UserRestrictionSession> _restrictionSessions;

        /// <summary>
        /// Колекція сесій обмежень користувача, якими керує агрегат.
        ///
        /// (Collection of user restriction sessions managed by the aggregate.)
        /// </summary>
        public IReadOnlyCollection<UserRestrictionSession> RestrictionSessions
            => _restrictionSessions.AsReadOnly();

        /// <summary>
        /// Поточні обмеження зі статусом Active, пов’язані із сесіями за типом.
        ///
        /// (Current restrictions with Active status, associated with sessions by type.)
        /// </summary>
        private readonly List<UserRestriction> _restrictions;

        /// <summary>
        /// Колекція обмежень користувача, якими керує агрегат.
        ///
        /// (Collection of user restrictions managed by the aggregate.)
        /// </summary>
        public IReadOnlyCollection<UserRestriction> Restrictions
            => _restrictions.AsReadOnly();

        /// <summary>
        /// Поточний запис видалення або null, якщо користувач не видалений.
        ///
        /// (The current deletion record, or null when the user is not deleted.)
        /// </summary>
        private UserDeletion? _deletion;

        /// <summary>
        /// Вказує, чи агрегат містить поточний запис про видалення користувача.
        ///
        /// (Indicates whether the aggregate contains a current user deletion record.)
        /// </summary>
        /// <remarks>
        /// Перевіряє лише наявність запису, а не чинність його строку.
        ///
        /// (Checks only whether the record is present, not whether it has expired.)
        /// </remarks>
        public bool IsDeleted => _deletion is not null;

        /// <summary>
        /// Поточна відкладена дія зі статусом Active або null.
        ///
        /// (The current pending action with Active status, or null.)
        /// </summary>
        private UserPendingAction? _action;

        /// <summary>
        /// Вказує, чи агрегат містить відкладену дію користувача.
        ///
        /// (Indicates whether the aggregate contains a pending user action.)
        /// </summary>
        /// <remarks>
        /// Перевіряє лише наявність запису, а не чинність його строку.
        ///
        /// (Checks only whether the record is present, not whether it has expired.)
        /// </remarks>
        public bool IsAction => _action is not null;

        /// <summary>
        /// Поточний запит скидання пароля зі статусом Active або null.
        ///
        /// (The current password reset request with Active status, or null.)
        /// </summary>
        private UserPasswordReset? _resetPassword;

        /// <summary>
        /// Вказує, чи агрегат містить поточний запис скидання пароля.
        ///
        /// (Indicates whether the aggregate contains a current password reset record.)
        /// </summary>
        /// <remarks>
        /// Перевіряє лише наявність запису, а не чинність його строку.
        ///
        /// (Checks only whether the record is present, not whether it has expired.)
        /// </remarks>
        public bool IsResetPasswword => _resetPassword is not null;
        #endregion

        #region Creation
        /// <summary>
        /// Установлює початковий стан нового користувача.
        ///
        /// (Initializes the state of a new user.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача, якому мають належати дані.
        ///
        /// (The identifier of the user who must own the data.)
        /// </param>
        /// <param name="login">
        /// Логін, використаний у відповідній операції.
        ///
        /// (The login used by the corresponding operation.)
        /// </param>
        /// <param name="password">
        /// Доменне представлення хешованого пароля.
        ///
        /// (The domain representation of the hashed password.)
        /// </param>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        private User(UserId userId, Login login, Password password, DateTimeOffset now)
            : base(userId, now)
        {
            Login = login;
            Password = password;
            Role = Role.User;
            UpdatedAt = null;
            LastLoginAt = null;
            FailedPasswordAttempts = 0;
            _restrictionSessions = new();
            _restrictions = new();
            _refreshTokens = new();
            _deletion = null;
            _action = null;
            _resetPassword = null;
        }

        /// <summary>
        /// Створює користувача з новим ідентифікатором і початковим станом.
        /// Додає зміну агрегату для збереження користувача
        /// та доменну подію його реєстрації.
        ///
        /// (Creates a user with a new identifier and initial state.
        /// Records an aggregate change for persisting the user
        /// and a domain event for the registration.)
        /// </summary>
        /// <param name="login">
        /// Перевірений логін користувача.
        ///
        /// (Validated user login.)
        /// </param>
        /// <param name="password">
        /// Доменне представлення пароля користувача, що містить його хеш.
        ///
        /// (Domain representation of the user's password, containing its hash.)
        /// </param>
        /// <param name="now">
        /// Час створення користувача.
        ///
        /// (Time the user was created.)
        /// </param>
        /// <returns>
        /// Створений агрегат користувача.
        ///
        /// (Created user aggregate.)
        /// </returns>
        public static User Create(Login login, Password password, DateTimeOffset now)
        {
            DomainGuard.AgainstNull<User>(
                OperationType.Create,
                (login, nameof(login)),
                (password, nameof(password))
            );

            var user = new User(UserId.Create(), login, password, now);

            user.AddDomainEvent(new UserRegisteredEvent(user.Id, user.Login, user.CreatedAt));

            user.AddAggregateChange(new UserCreated(user, now));

            return user;
        }
        #endregion
    }
}
