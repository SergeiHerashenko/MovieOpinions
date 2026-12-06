namespace Authorization.Domain.Common.Exceptions.Interfaces
{
    /// <summary>
    /// Контракт типізованого діагностичного коду внутрішнього винятку.
    ///
    /// (Contract for a strongly typed diagnostic code of an internal exception.)
    /// </summary>
    /// <remarks>
    /// Реалізація повинна повертати непорожній код,
    /// незмінний протягом життя екземпляра.
    ///
    /// (Implementations must return a non-blank code
    /// that remains unchanged throughout the instance's lifetime.)
    /// </remarks>
    public interface IExceptionCode
    {
        /// <summary>
        /// Стабільне рядкове представлення діагностичного коду.
        ///
        /// (Stable string representation of the diagnostic code.)
        /// </summary>
        string Code { get; }
    }
}
