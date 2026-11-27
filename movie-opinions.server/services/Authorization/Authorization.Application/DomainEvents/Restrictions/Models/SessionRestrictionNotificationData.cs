namespace Authorization.Application.DomainEvents.Restrictions.Models
{
    /// <summary>
    /// Містить дані сесії обмежень для формування сповіщення.
    ///
    /// (Contains restriction-session data used to compose a notification.)
    /// </summary>
    public sealed class SessionRestrictionNotificationData
    {
        /// <summary>
        /// Дані окремих обмежень із причинами для вмісту сповіщення.
        ///
        /// (Individual restriction details, including reasons, for the notification content.)
        /// </summary>
        public IReadOnlyCollection<RestrictionDetails> RestrictionDetails { get; }

        /// <summary>
        /// Текстове позначення типу сесії обмежень.
        ///
        /// (The textual representation of the restriction-session type.)
        /// </summary>
        public string RestrictionType { get; }

        /// <summary>
        /// Сумарна тривалість сесії обмежень у хвилинах.
        ///
        /// (The total restriction-session duration in minutes.)
        /// </summary>
        public int TotalBlockedMinutes { get; }

        /// <summary>
        /// Містить передані дані сесії для запиту на сповіщення.
        ///
        /// (Stores the supplied session data for the notification request.)
        /// </summary>
        /// <param name="restrictionDetails">
        /// Дані обмежень із причинами їх накладення.
        ///
        /// (Restriction details including the reasons they were imposed.)
        /// </param>
        /// <param name="totalBlockedMinutes">
        /// Сумарна тривалість сесії у хвилинах.
        ///
        /// (The total session duration in minutes.)
        /// </param>
        /// <param name="restrictionType">
        /// Текстове позначення типу обмеження.
        ///
        /// (The textual restriction-type representation.)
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
    /// Містить назву та тривалість окремого обмеження для сповіщення.
    ///
    /// (Contains the name and duration of an individual restriction for a notification.)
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
        /// Тривалість окремого правила обмеження у хвилинах.
        ///
        /// (The duration of the individual restriction rule in minutes.)
        /// </summary>
        public int RestrictionMinutes { get; }

        /// <summary>
        /// Ініціалізує назву та тривалість обмеження.
        ///
        /// (Initializes the restriction name and duration.)
        /// </summary>
        /// <param name="nameRestriction">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="restrictionMinutes">
        /// Тривалість правила обмеження у хвилинах.
        ///
        /// (The restriction rule duration in minutes.)
        /// </param>
        public RestrictionInfo(
            string nameRestriction,
            int restrictionMinutes)
        {
            NameRestriction = nameRestriction;
            RestrictionMinutes = restrictionMinutes;
        }
    }

    /// <summary>
    /// Доповнює дані обмеження причиною його накладення.
    ///
    /// (Extends restriction notification data with the reason it was imposed.)
    /// </summary>
    public sealed class RestrictionDetails : RestrictionInfo
    {
        /// <summary>
        /// Причина накладення обмеження або порожній рядок, якщо її не передано.
        ///
        /// (The reason for imposing the restriction, or an empty string when none was supplied.)
        /// </summary>
        public string ReasonRestriction { get; }

        /// <summary>
        /// Ініціалізує дані обмеження та замінює відсутню причину порожнім рядком.
        ///
        /// (Initializes the restriction details and replaces a missing reason with an empty string.)
        /// </summary>
        /// <param name="nameRestriction">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="restrictionMinutes">
        /// Тривалість правила обмеження у хвилинах.
        ///
        /// (The restriction rule duration in minutes.)
        /// </param>
        /// <param name="reasonRestriction">
        /// Причина накладення або null за її відсутності.
        ///
        /// (The reason for imposing the restriction, or null when absent.)
        /// </param>
        public RestrictionDetails(
            string nameRestriction,
            int restrictionMinutes,
            string? reasonRestriction)
            : base(nameRestriction, restrictionMinutes)
        {
            ReasonRestriction = reasonRestriction ?? string.Empty;
        }
    }
}
