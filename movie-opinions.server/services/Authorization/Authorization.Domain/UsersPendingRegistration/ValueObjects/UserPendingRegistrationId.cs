using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;

namespace Authorization.Domain.UsersPendingRegistration.ValueObjects
{
    /// <summary>
    /// Представляє типізований ідентифікатор агрегату незавершеної реєстрації.
    ///
    /// (Represents the typed identifier of a pending registration aggregate.)
    /// </summary>
    /// <remarks>
    /// Нові значення створюються як UUIDv7. Під час відновлення допускається
    /// будь-який непорожній Guid. Рівність визначається значенням ідентифікатора та
    /// конкретним типом об'єкта-значення.
    ///
    /// (New values are generated as UUIDv7. Restoration accepts any non-empty Guid.
    /// Equality is determined by the identifier value and the concrete value-object
    /// type.)
    /// </remarks>
    public sealed class UserPendingRegistrationId : AggregateRootId<Guid>
    {
        /// <summary>
        /// Незмінне значення ідентифікатора незавершеної реєстрації.
        ///
        /// (The immutable pending registration identifier value.)
        /// </summary>
        public override Guid Value { get; }

        /// <summary>
        /// Зберігає передане значення ідентифікатора.
        ///
        /// (Stores the supplied identifier value.)
        /// </summary>
        /// <remarks>
        /// Коректність значення забезпечується методами Create та Restore.
        ///
        /// (The Create and Restore methods ensure the value is valid.)
        /// </remarks>
        /// <param name="value">
        /// Згенероване або перевірене непорожнє значення Guid.
        ///
        /// (The generated or validated non-empty Guid value.)
        /// </param>
        private UserPendingRegistrationId(Guid value)
        {
            Value = value;
        }

        #region Creation
        /// <summary>
        /// Створює новий типізований ідентифікатор незавершеної реєстрації на основі
        /// UUIDv7.
        ///
        /// (Creates a new typed pending registration identifier based on UUIDv7.)
        /// </summary>
        /// <returns>
        /// Новий ідентифікатор агрегату.
        ///
        /// (A new aggregate identifier.)
        /// </returns>
        public static UserPendingRegistrationId Create()
        {
            return new(Guid.CreateVersion7());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює типізований ідентифікатор незавершеної реєстрації зі збереженого
        /// Guid.
        ///
        /// (Restores a typed pending registration identifier from a persisted Guid.)
        /// </summary>
        /// <param name="value">
        /// Збережене непорожнє значення ідентифікатора.
        ///
        /// (The persisted non-empty identifier value.)
        /// </param>
        /// <returns>
        /// Ідентифікатор із переданим значенням без генерації нового Guid.
        ///
        /// (An identifier containing the supplied value without generating a new Guid.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Передане значення дорівнює Guid.Empty.
        ///
        /// (The supplied value is Guid.Empty.)
        /// </exception>
        public static UserPendingRegistrationId Restore(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw DomainDataInconsistencyException.Empty<UserPendingRegistrationId>(nameof(value));
            }

            return new(value);
        }
        #endregion

        /// <summary>
        /// Неявно повертає базове значення Guid із типізованого ідентифікатора.
        ///
        /// (Implicitly returns the underlying Guid value from the typed identifier.)
        /// </summary>
        /// <param name="data">
        /// Ненульовий типізований ідентифікатор незавершеної реєстрації.
        ///
        /// (The non-null typed pending registration identifier.)
        /// </param>
        /// <returns>
        /// Значення Value переданого ідентифікатора.
        ///
        /// (The Value of the supplied identifier.)
        /// </returns>
        /// <exception cref="NullReferenceException">
        /// Переданий ідентифікатор дорівнює null.
        ///
        /// (The supplied identifier is null.)
        /// </exception>
        public static implicit operator Guid(UserPendingRegistrationId data)
            => data.Value;
    }
}
