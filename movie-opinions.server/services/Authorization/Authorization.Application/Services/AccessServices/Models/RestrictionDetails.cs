namespace Authorization.Application.Services.AccessServices.Models
{
    public sealed class RestrictionDetails
    {
        public string Name { get; }

        public int DurationMinutes { get; }

        public string? Reason { get; }

        private RestrictionDetails(string name, int durationMinutes, string? reason)
        {
            Name = name;
            DurationMinutes = durationMinutes;
            Reason = reason;
        }

        public static RestrictionDetails Create(string name, int durationMinutes, string? reason)
        {
            return new(name, durationMinutes, reason);
        }
    }
}
