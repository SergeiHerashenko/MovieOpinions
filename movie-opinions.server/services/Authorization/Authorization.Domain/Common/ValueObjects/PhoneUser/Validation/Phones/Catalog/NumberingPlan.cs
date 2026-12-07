namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog
{
    internal sealed class NumberingPlan
    {
        public required string MobileNumberPattern { get; init; }

        public required string? FixedLineNumberPattern { get; init; }
    }
}
