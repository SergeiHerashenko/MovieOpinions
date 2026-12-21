using Authorization.Application.Services.AccessServices.Models.Interfaces;

namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Представляє відсутність додаткових деталей доступу.
    ///
    /// (Represents the absence of additional access details.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    /// <remarks>
    /// Заміщує null у результаті перевірки доступу.
    ///
    /// (Replaces null in an access-check result.)
    /// </remarks>
    public sealed class NoAccessDetails<TId> : IAccessDetails<TId>
    {
        /// <summary>
        /// Єдиний екземпляр для заданого типу ідентифікатора.
        ///
        /// (The single instance for the given identifier type.)
        /// </summary>
        public static NoAccessDetails<TId> Instance { get; } = new();

        /// <summary>
        /// Обмежує створення екземплярів внутрішньою ініціалізацією.
        ///
        /// (Restricts instance creation to internal initialization.)
        /// </summary>
        private NoAccessDetails() { }
    }
}
