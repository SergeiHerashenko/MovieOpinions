namespace Authorization.Domain.Common.Errors.Interfaces
{
    /// <summary>
    /// Визначає спільний контракт типізованого коду очікуваної помилки.
    ///
    /// (Defines a shared contract for a typed code of an expected failure.)
    /// </summary>
    public interface IErrorCode
    {
        /// <summary>
        /// Рядкове значення коду для ідентифікації,
        /// мапінгу та локалізації помилки.
        ///
        /// (String code value used for error identification,
        /// mapping, and localization.)
        /// </summary>
        string Value { get; }
    }
}
