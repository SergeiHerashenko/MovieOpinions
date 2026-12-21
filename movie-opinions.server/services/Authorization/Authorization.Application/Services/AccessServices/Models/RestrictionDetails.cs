namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Містить прикладне представлення окремого обмеження.
    ///
    /// (Contains the application representation of an individual restriction.)
    /// </summary>
    public sealed class RestrictionDetails
    {
        /// <summary>
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Тривалість правила у хвилинах.
        ///
        /// (The rule duration in minutes.)
        /// </summary>
        public int DurationMinutes { get; }

        /// <summary>
        /// Причина накладення обмеження або null.
        ///
        /// (The restriction reason or null.)
        /// </summary>
        public string? Reason { get; }

        /// <summary>
        /// Зберігає дані правила та причину обмеження.
        ///
        /// (Stores the rule details and restriction reason.)
        /// </summary>
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість правила у хвилинах.
        ///
        /// (The rule duration in minutes.)
        /// </param>
        /// <param name="reason">
        /// Причина накладення обмеження або null.
        ///
        /// (The restriction reason or null.)
        /// </param>
        private RestrictionDetails(string name, int durationMinutes, string? reason)
        {
            Name = name;
            DurationMinutes = durationMinutes;
            Reason = reason;
        }

        /// <summary>
        /// Створює модель деталей обмеження.
        ///
        /// (Creates a restriction-details model.)
        /// </summary>
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість правила у хвилинах.
        ///
        /// (The rule duration in minutes.)
        /// </param>
        /// <param name="reason">
        /// Причина накладення обмеження або null.
        ///
        /// (The restriction reason or null.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static RestrictionDetails Create(string name, int durationMinutes, string? reason)
        {
            return new(name, durationMinutes, reason);
        }
    }
}
