namespace Authorization.Application.Abstractions.Clock
{
    /// <summary>
    /// Надає час для виконання прикладних і доменних операцій.
    ///
    /// (Provides time for application and domain operations.)
    /// </summary>
    public interface IClock
    {
        /// <summary>
        /// Поточний момент часу в UTC.
        ///
        /// (The current point in time in UTC.)
        /// </summary>
        DateTimeOffset UtcNow { get; }
    }
}
