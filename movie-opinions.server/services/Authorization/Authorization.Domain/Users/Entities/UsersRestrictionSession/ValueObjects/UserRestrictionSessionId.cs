using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;

namespace Authorization.Domain.Users.Entities.UsersRestrictionSession.ValueObjects
{
    /// <summary>
    /// Строго типізований ідентифікатор сесії обмежень користувача.
    ///
    /// (Strongly typed identifier of a user restriction session.)
    /// </summary>
    public sealed class UserRestrictionSessionId : StronglyTypedId<Guid>
    {
        /// <summary>
        /// Скалярне значення ідентифікатора.
        ///
        /// (Scalar value of the identifier.)
        /// </summary>
        public override Guid Value { get; }

        /// <summary>
        /// Зберігає підготовлені значення без повторної валідації; перевірки виконує
        /// відповідна фабрика.
        ///
        /// (Stores prepared values without revalidating them; the corresponding factory
        /// performs validation.)
        /// </summary>
        /// <param name="value">
        /// Попередньо перевірене значення Guid ідентифікатора.
        ///
        /// (The validated identifier Guid value.)
        /// </param>
        private UserRestrictionSessionId(Guid value)
        {
            Value = value;
        }

        #region Creation
        /// <summary>
        /// Створює новий ідентифікатор на основі UUID версії 7.
        ///
        /// (Creates a new identifier based on a version 7 UUID.)
        /// </summary>
        /// <returns>
        /// Новий ідентифікатор на основі UUID версії 7.
        ///
        /// (The new UUID version 7 identifier.)
        /// </returns>
        internal static UserRestrictionSessionId Create()
        {
            return new(Guid.CreateVersion7());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює ідентифікатор зі збереженого скалярного значення.
        ///
        /// (Restores the identifier from its persisted scalar value.)
        /// </summary>
        /// <param name="value">
        /// Збережене значення ідентифікатора.
        ///
        /// (The persisted identifier value.)
        /// </param>
        /// <returns>
        /// Відновлений ідентифікатор сесії обмежень.
        ///
        /// (The restored restriction session identifier.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо збережене значення дорівнює Guid.Empty.
        ///
        /// (Thrown when the persisted value is Guid.Empty.)
        /// </exception>
        public static UserRestrictionSessionId Restore(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw DomainDataInconsistencyException.Empty<UserRestrictionSessionId>(nameof(value));
            }

            return new(value);
        }
        #endregion

        /// <summary>
        /// Неявно перетворює ідентифікатор сесії обмежень
        /// на його значення Guid.
        ///
        /// (Implicitly converts the restriction session identifier
        /// to its Guid value.)
        /// </summary>
        /// <param name="data">
        /// Типізований ідентифікатор для перетворення.
        ///
        /// (The typed identifier to convert.)
        /// </param>
        /// <returns>
        /// Скалярне значення Guid ідентифікатора.
        ///
        /// (The scalar identifier Guid value.)
        /// </returns>
        public static implicit operator Guid(UserRestrictionSessionId data)
            => data.Value;
    }
}
