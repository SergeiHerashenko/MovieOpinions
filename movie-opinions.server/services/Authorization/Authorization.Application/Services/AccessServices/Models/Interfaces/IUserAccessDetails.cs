namespace Authorization.Application.Services.AccessServices.Models.Interfaces
{
    /// <summary>
    /// Позначає деталі доступу, пов’язані з конкретним користувачем.
    ///
    /// (Marks access details associated with a specific user.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public interface IUserAccessDetails<TId> : IAccessDetails<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </summary>
        public TId UserId { get; }
    }
}
