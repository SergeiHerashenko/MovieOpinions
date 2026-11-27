namespace Authorization.Application.Services.Access.Models
{
    /// <summary>
    /// Явно представляє відсутність додаткових деталей перевірки доступу.
    /// </summary>
    public sealed class NoAccessDetails : IAccessDetails
    {
        /// <summary>
        /// Спільний екземпляр, який явно позначає відсутність деталей перевірки доступу.
        ///
        /// (The shared instance explicitly representing the absence of access details.)
        /// </summary>
        public static NoAccessDetails Instance { get; } = new();

        /// <summary>
        /// Створює спільний екземпляр явної відсутності деталей.
        ///
        /// (Creates the shared instance representing the absence of details.)
        /// </summary>
        private NoAccessDetails() { }
    }
}
