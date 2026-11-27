using Authorization.Domain.Common.Errors;
using Authorization.Domain.Results;

namespace Authorization.Application.Services.OperationResult
{
    /// <summary>
    /// Поєднує результат прикладної операції з ознакою змін агрегату користувача.
    ///
    /// (Combines an application operation result with a user-aggregate change flag.)
    /// </summary>
    /// <remarks>
    /// Відмова операції не означає відсутність змін. Фабрики лише описують результат; збереження виконує
    /// викликаючий сценарій.
    ///
    /// (An operation failure does not imply that no changes occurred. The factories only describe the result; the
    /// calling workflow performs persistence.)
    /// </remarks>
    public sealed class UserOperationResult
    {
        /// <summary>
        /// Очікуваний успіх або набір помилок прикладної операції.
        ///
        /// (The expected success or errors of the application operation.)
        /// </summary>
        public Result OperationResult { get; }

        /// <summary>
        /// Вказує, чи операція повідомила про зміни агрегату, які має зберегти викликач.
        ///
        /// (Indicates whether the operation reported aggregate changes for the caller to persist.)
        /// </summary>
        public bool UserChanged { get; }

        /// <summary>
        /// Зберігає результат операції й ознаку змін, визначені фабрикою.
        ///
        /// (Stores the operation result and change flag selected by the factory.)
        /// </summary>
        /// <param name="operationResult">
        /// Очікуваний результат прикладної операції.
        ///
        /// (The expected application operation result.)
        /// </param>
        /// <param name="userChanged">
        /// Ознака змін агрегату, передана фабрикою результату.
        ///
        /// (The aggregate-change flag supplied by the result factory.)
        /// </param>
        private UserOperationResult(
            Result operationResult,
            bool userChanged)
        {
            OperationResult = operationResult;
            UserChanged = userChanged;
        }

        /// <summary>
        /// Створює успішний результат без ознаки змін користувача.
        ///
        /// (Creates a successful operation result reporting no user changes.)
        /// </summary>
        public static UserOperationResult Success()
            => new(
                Result.Success(),
                userChanged: false
            );

        /// <summary>
        /// Створює успішний результат з ознакою змін користувача.
        ///
        /// (Creates a successful operation result reporting user changes.)
        /// </summary>
        public static UserOperationResult SuccessWithChanges()
            => new(
                Result.Success(),
                userChanged: true
            );

        /// <summary>
        /// Створює результат відмови без ознаки змін користувача.
        ///
        /// (Creates a failed operation result reporting no user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        public static UserOperationResult Failure(Error error)
            => new(
                Result.Failure(error),
                userChanged: false
            );

        /// <summary>
        /// Створює результат відмови без ознаки змін користувача.
        ///
        /// (Creates a failed operation result reporting no user changes.)
        /// </summary>
        /// <param name="errors">
        /// Колекція очікуваних помилок операції.
        ///
        /// (The collection of expected operation errors.)
        /// </param>
        public static UserOperationResult Failure(IEnumerable<Error> errors)
            => new(
                Result.Failure(errors),
                userChanged: false
            );

        /// <summary>
        /// Створює результат відмови з ознакою змін користувача.
        ///
        /// (Creates a failed operation result reporting user changes.)
        /// </summary>
        /// <param name="error">
        /// Очікувана помилка операції.
        ///
        /// (The expected operation error.)
        /// </param>
        public static UserOperationResult FailureWithChanges(Error error)
            => new(
                Result.Failure(error),
                userChanged: true
            );

        /// <summary>
        /// Створює результат відмови з ознакою змін користувача.
        ///
        /// (Creates a failed operation result reporting user changes.)
        /// </summary>
        /// <param name="errors">
        /// Колекція очікуваних помилок операції.
        ///
        /// (The collection of expected operation errors.)
        /// </param>
        public static UserOperationResult FailureWithChanges(
            IEnumerable<Error> errors)
            => new(
                Result.Failure(errors),
                userChanged: true
            );
    }
}
