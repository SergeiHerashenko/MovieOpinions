using Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Authorization.Domain.UnitTests.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog
{
    public class PhoneMobilePatternsCatalogTests
    {
        private static IReadOnlyDictionary<string, NumberingPlan> Entries =>
            (IReadOnlyDictionary<string, NumberingPlan>)typeof(PhoneMobilePatternsCatalog)
                .GetField("Catalog", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;

        public static IEnumerable<object[]> PatternCases() => Entries.Keys.OrderBy(x => x)
            .Select(code => new object[] { code });

        [Theory]
        [MemberData(nameof(PatternCases))]
        public void CatalogEntry_RegexPatternsCompileAndRejectNonNumbers(string code)
        {
            var plan = Entries[code];
            var mobile = new Regex(plan.MobileNumberPattern, RegexOptions.None, TimeSpan.FromSeconds(1));

            Assert.DoesNotMatch(mobile, "not-a-number");
            Assert.DoesNotMatch(mobile, "");

            if (plan.FixedLineNumberPattern is not null)
            {
                var fixedLine = new Regex(plan.FixedLineNumberPattern, RegexOptions.None, TimeSpan.FromSeconds(1));

                Assert.DoesNotMatch(fixedLine, "not-a-number");
                Assert.DoesNotMatch(fixedLine, "");
            }

            Assert.False(PhoneMobilePatternsCatalog.IsUnambiguouslyMobile(code, "not-a-number"));
        }

        [Theory]
        [InlineData("+380", "981234567", true)]
        [InlineData("+380", "441234567", false)]
        [InlineData("+44", "7700123456", true)]
        [InlineData("+7", "7012345678", true)]
        [InlineData("+7", "6012345678", false)]
        [InlineData("+1", "2025550123", false)]
        [InlineData("+999", "981234567", false)]
        [InlineData("+380", "", false)]
        [InlineData("+380", "0981234567", false)]
        public void IsUnambiguouslyMobile_GoldenExamples_FollowsCurrentPatterns(
            string code,
            string number,
            bool expected)
        {
            Assert.Equal(expected, PhoneMobilePatternsCatalog.IsUnambiguouslyMobile(code, number));
        }
    }
}
