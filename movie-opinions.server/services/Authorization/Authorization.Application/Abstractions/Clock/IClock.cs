namespace Authorization.Application.Abstractions.Clock
{
    /// <summary>
    /// Визначає джерело поточного часу для прикладних сценаріїв.
    ///
    /// (Defines the current-time source for application workflows.)
    /// </summary>
    public interface IClock
    {
        /// <summary>
        /// Повертає поточний момент часу в UTC.
        ///
        /// (Gets the current UTC instant.)
        /// </summary>
        DateTimeOffset UtcNow { get; }
    }
}
