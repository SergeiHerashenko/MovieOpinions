using Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog;
using Authorization.Domain.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog.Enums;
using System.Reflection;

namespace Authorization.Domain.UnitTests.Common.ValueObjects.PhoneUser.Validation.Phones.Catalog
{
    /// <summary>
    /// Перевіряє власні поточні дані каталогу без звіряння із зовнішніми довідниками.
    ///
    /// (Checks the current built-in catalog data without comparing external reference sources.)
    /// </summary>
    public class PhoneNumberingPlanCatalogTests
    {
        private static IReadOnlyDictionary<string, PhoneInfo> Entries =>
            (IReadOnlyDictionary<string, PhoneInfo>)typeof(PhoneNumberingPlanCatalog)
                .GetField("Catalog", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;

        public static IEnumerable<object[]> EntryCases() => Entries.Keys.OrderBy(x => x)
            .Select(name => new object[] { name });

        public static IEnumerable<object[]> LengthCases()
        {
            // Для спільного коду очікування враховує об'єднання довжин усіх записів.
            // A shared calling code uses the union of lengths across all matching entries.
            var codes = Entries.Values.SelectMany(value => value.CountryCodes).Distinct().OrderBy(x => x);

            foreach (var code in codes)
            {
                var permitted = Entries.Values.Where(value => value.CountryCodes.Contains(code))
                    .SelectMany(value => value.NationalNumberLengths).ToHashSet();

                var minimum = permitted.Min();
                var maximum = permitted.Max();

                var candidates = permitted.SelectMany(value => new[] { value - 1, value, value + 1 })
                    .Concat(new[] { int.MinValue, -1, 0, int.MaxValue }).Distinct().OrderBy(x => x);

                foreach (var length in candidates)
                {
                    var expected = permitted.Contains(length) ? "Valid"
                        : length < minimum ? "NationalNumberTooShort"
                        : length > maximum ? "NationalNumberTooLong"
                        : "UnsupportedNationalNumberLength";

                    yield return new object[] { code, length, expected };
                }
            }
        }

        [Theory]
        [MemberData(nameof(EntryCases))]
        public void CatalogEntry_ContainsCallingCodesAndPositiveNationalLengths(string country)
        {
            Assert.False(string.IsNullOrWhiteSpace(country));

            var entry = Entries[country];

            Assert.NotEmpty(entry.CountryCodes);
            Assert.NotEmpty(entry.NationalNumberLengths);
            Assert.All(entry.CountryCodes, code => Assert.Matches(@"\A\+[1-9][0-9]{0,2}\z", code));
            Assert.All(entry.NationalNumberLengths, length => Assert.True(length > 0));
        }

        [Theory]
        [MemberData(nameof(LengthCases))]
        public void CheckNumberingPlan_ConfiguredAndBoundaryLengths_ReturnsCorrectClassification(
            string code,
            int length,
            string expected)
        {
            var result = PhoneNumberingPlanCatalog.CheckNumberingPlan(code, length);

            Assert.Equal(expected, result.Status.ToString());
            Assert.Equal(expected == "Valid", result.IsSuccess);
        }

        [Theory]
        [InlineData("")]
        [InlineData("380")]
        [InlineData("+000")]
        [InlineData("+999")]
        public void CheckNumberingPlan_UnknownCallingCode_ReturnsUnknownCode(string code)
        {
            var result = PhoneNumberingPlanCatalog.CheckNumberingPlan(code, 9);

            Assert.Equal(PhoneNumberingPlanCheckStatus.UnknownCountryCode, result.Status);
            Assert.False(result.IsSuccess);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void CheckResult_DefinedStatus_SuccessIsDerivedOnlyFromValidStatus(int rawStatus)
        {
            var status = (PhoneNumberingPlanCheckStatus)rawStatus;
            var value = new PhoneNumberingPlanCheckResult(status);

            Assert.Equal(status, value.Status);
            Assert.Equal(status == PhoneNumberingPlanCheckStatus.Valid, value.IsSuccess);
        }
    }
}
