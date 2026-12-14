namespace Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog
{
    /// <summary>
    /// Містить регулярні вирази мобільних та, за наявності, стаціонарних номерів для
    /// одного міжнародного коду.
    ///
    /// (Contains regular expressions for mobile and, when available, fixed-line
    /// numbers under one international calling code.)
    /// </summary>
    internal sealed class NumberingPlan
    {
        /// <summary>
        /// Регулярний вираз мобільних номерів для відповідного міжнародного коду.
        ///
        /// (The mobile-number regular expression for the corresponding international
        /// calling code.)
        /// </summary>
        public required string MobileNumberPattern { get; init; }

        /// <summary>
        /// Регулярний вираз стаціонарних номерів або null, якщо окремого шаблону немає.
        ///
        /// (The fixed-line regular expression, or null when no separate pattern is
        /// available.)
        /// </summary>
        public required string? FixedLineNumberPattern { get; init; }
    }
}
