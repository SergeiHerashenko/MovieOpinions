namespace Authorization.Application.DomainEvents.Restrictions.Models
{
    public sealed class SessionRestrictionNotificationData
    {
        public IReadOnlyCollection<RestrictionDetails> RestrictionDetails { get; }

        public string RestrictionType { get; }

        public int TotalBlockedMinutes { get; }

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

    public class RestrictionInfo
    {
        public string NameRestriction { get; }

        public int RestrictionMinutes { get; }

        public RestrictionInfo(string nameRestriction, int restrictionMinutes)
        {
            NameRestriction = nameRestriction;
            RestrictionMinutes = restrictionMinutes;
        }
    }

    public sealed class RestrictionDetails : RestrictionInfo
    {
        public string ReasonRestriction { get; }

        public RestrictionDetails(string nameRestriction, int restrictionMinutes, string? reasonRestriction)
            : base(nameRestriction, restrictionMinutes)
        {
            ReasonRestriction = reasonRestriction ?? string.Empty;
        }
    }
}
