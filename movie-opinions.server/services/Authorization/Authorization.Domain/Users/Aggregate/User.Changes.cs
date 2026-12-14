using Authorization.Domain.Users.AggregateChanges.Users;

namespace Authorization.Domain.Users.Aggregate
{
    public partial class User
    {
        /// <summary>
        /// Фіксує час останньої зміни агрегату й залишає одну актуальну зміну UserUpdated
        /// для цього користувача.
        ///
        /// (Records the last aggregate modification time and keeps one current
        /// UserUpdated change for this user.)
        /// </summary>
        /// <remarks>
        /// Викликається після фактичної зміни користувача або дочірньої сутності.
        /// Попередні UserUpdated цього користувача замінюються; інші зміни й доменні
        /// події зберігаються.
        ///
        /// (Call after an actual change to the user or a child entity. Earlier
        /// UserUpdated entries for this user are replaced; other changes and domain
        /// events are preserved.)
        /// </remarks>
        /// <param name="now">
        /// Час операції, переданий викликачем; для сценарію слід використовувати один і
        /// той самий момент UTC.
        ///
        /// (The caller-supplied operation time; use the same UTC instant throughout the
        /// operation.)
        /// </param>
        private void RecordUserUpdate(DateTimeOffset now)
        {
            UpdatedAt = now;

            AddOrReplaceAggregateChange(
                new UserUpdated(this, now),
                change => change is UserUpdated update
                && update.User.Id == Id
            );
        }
    }
}
