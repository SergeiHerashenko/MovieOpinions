namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword
{
    public static class PlainPasswordConstraints
    {
        public const int MAX_LENGTH_PLAIN_PASSWORD = 64;

        public const int MIN_LENGTH_PLAIN_PASSWORD = 8;

        public static bool HasDigit(string? value)
            => value?.Any(char.IsAsciiDigit) == true;

        public static bool HasLowercase(string? value)
            => value?.Any(char.IsLower) == true;

        public static bool HasUppercase(string? value)
            => value?.Any(char.IsUpper) == true;
    }
}
