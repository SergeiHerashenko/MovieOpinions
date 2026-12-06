namespace Authorization.Domain.Common.ValueObjects.PasswordUser.Validation.ValidatedPlainPassword
{
    /// <summary>
    /// Визначає спільні обмеження довжини й складу нового пароля
    /// для доменних правил та вхідної валідації Application.
    ///
    /// (Defines shared length and character requirements for a new password
    /// used by domain rules and Application input validation.)
    /// </summary>
    public static class PlainPasswordConstraints
    {
        /// <summary>
        /// Максимальна довжина нового пароля в кодових одиницях UTF-16,
        /// визначена через string.Length.
        ///
        /// (The maximum new-password length in UTF-16 code units,
        /// measured using string.Length.)
        /// </summary>
        public const int MAX_LENGTH_PLAIN_PASSWORD = 64;

        /// <summary>
        /// Мінімальна довжина нового пароля в кодових одиницях UTF-16,
        /// визначена через string.Length.
        ///
        /// (The minimum new-password length in UTF-16 code units,
        /// measured using string.Length.)
        /// </summary>
        public const int MIN_LENGTH_PLAIN_PASSWORD = 8;

        /// <summary>
        /// Перевіряє наявність хоча б однієї ASCII-цифри.
        ///
        /// (Checks for at least one ASCII digit.)
        /// </summary>
        /// <param name="value">
        /// Значення для перевірки; може бути null.
        ///
        /// (The value to check; may be null.)
        /// </param>
        /// <returns>
        /// true, якщо потрібний символ знайдено; для null або порожнього рядка — false.
        ///
        /// (true if the required character exists; false for null or an empty string.)
        /// </returns>
        public static bool HasDigit(string? value)
            => value?.Any(char.IsAsciiDigit) == true;

        /// <summary>
        /// Перевіряє наявність хоча б однієї літери нижнього регістру.
        ///
        /// (Checks for at least one lowercase letter.)
        /// </summary>
        /// <param name="value">
        /// Значення для перевірки; може бути null.
        ///
        /// (The value to check; may be null.)
        /// </param>
        /// <returns>
        /// true, якщо потрібний символ знайдено; для null або порожнього рядка — false.
        ///
        /// (true if the required character exists; false for null or an empty string.)
        /// </returns>
        public static bool HasLowercase(string? value)
            => value?.Any(char.IsLower) == true;

        /// <summary>
        /// Перевіряє наявність хоча б однієї літери верхнього регістру.
        ///
        /// (Checks for at least one uppercase letter.)
        /// </summary>
        /// <param name="value">
        /// Значення для перевірки; може бути null.
        ///
        /// (The value to check; may be null.)
        /// </param>
        /// <returns>
        /// true, якщо потрібний символ знайдено; для null або порожнього рядка — false.
        ///
        /// (true if the required character exists; false for null or an empty string.)
        /// </returns>
        public static bool HasUppercase(string? value)
            => value?.Any(char.IsUpper) == true;
    }
}
