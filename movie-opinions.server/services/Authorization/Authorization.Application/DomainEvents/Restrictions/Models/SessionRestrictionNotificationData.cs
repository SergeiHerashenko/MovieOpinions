namespace Authorization.Application.DomainEvents.Restrictions.Models
{
    /// <summary>
    /// Містить додаткові дані сповіщення про створення сесії обмежень.
    ///
    /// (Contains additional data for a restriction-session creation
    /// notification.)
    /// </summary>
    public sealed class SessionRestrictionNotificationData
    {
        /// <summary>
        /// Дані обмежень для сповіщення.
        ///
        /// (The restriction details for the notification.)
        /// </summary>
        public IReadOnlyCollection<RestrictionDetails> RestrictionDetails { get; }

        /// <summary>
        /// Текстове представлення типу обмеження.
        ///
        /// (The textual restriction type representation.)
        /// </summary>
        public string RestrictionType { get; }

        /// <summary>
        /// Сумарна тривалість сесії у хвилинах.
        ///
        /// (The total session duration in minutes.)
        /// </summary>
        public int TotalBlockedMinutes { get; }

        /// <summary>
        /// Зберігає деталі, тип і сумарну тривалість сесії.
        ///
        /// (Stores the session details, type, and total duration.)
        /// </summary>
        /// <param name="restrictionDetails">
        /// Дані обмежень для сповіщення.
        ///
        /// (The restriction details for the notification.)
        /// </param>
        /// <param name="totalBlockedMinutes">
        /// Сумарна тривалість сесії у хвилинах.
        ///
        /// (The total session duration in minutes.)
        /// </param>
        /// <param name="restrictionType">
        /// Текстове представлення типу обмеження.
        ///
        /// (The textual restriction type representation.)
        /// </param>
        public SessionRestrictionNotificationData(
            IReadOnlyCollection<RestrictionDetails> restrictionDetails,
            int totalBlockedMinutes,
            string restrictionType)
        {
            RestrictionDetails = restrictionDetails;
            TotalBlockedMinutes = totalBlockedMinutes;
            RestrictionType = restrictionType;
        }
    }

    /// <summary>
    /// Містить основні дані правила обмеження для сповіщень.
    ///
    /// (Contains basic restriction rule data for notifications.)
    /// </summary>
    public class RestrictionInfo
    {
        /// <summary>
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </summary>
        public string NameRestriction { get; }

        /// <summary>
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </summary>
        public int RestrictionMinutes { get; }

        /// <summary>
        /// Зберігає назву правила та тривалість обмеження.
        ///
        /// (Stores the rule name and restriction duration.)
        /// </summary>
        /// <param name="nameRestriction">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="restrictionMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        public RestrictionInfo(string nameRestriction, int restrictionMinutes)
        {
            NameRestriction = nameRestriction;
            RestrictionMinutes = restrictionMinutes;
        }
    }

    /// <summary>
    /// Доповнює основні дані обмеження його причиною.
    ///
    /// (Extends basic restriction data with its reason.)
    /// </summary>
    public sealed class RestrictionDetails : RestrictionInfo
    {
        /// <summary>
        /// Причина обмеження або порожній рядок за її відсутності.
        ///
        /// (The restriction reason or an empty string when absent.)
        /// </summary>
        public string ReasonRestriction { get; }

        /// <summary>
        /// Зберігає дані обмеження та нормалізує відсутню причину.
        ///
        /// (Stores restriction data and normalizes a missing reason.)
        /// </summary>
        /// <param name="nameRestriction">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="restrictionMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <param name="reasonRestriction">
        /// Причина обмеження або null.
        ///
        /// (The restriction reason or null.)
        /// </param>
        public RestrictionDetails(string nameRestriction, int restrictionMinutes, string? reasonRestriction)
            : base(nameRestriction, restrictionMinutes)
        {
            ReasonRestriction = reasonRestriction ?? string.Empty;
        }
    }
}
