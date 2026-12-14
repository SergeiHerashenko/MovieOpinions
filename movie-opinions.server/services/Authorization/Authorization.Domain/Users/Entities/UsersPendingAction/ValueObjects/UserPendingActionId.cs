using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;

namespace Authorization.Domain.Users.Entities.UsersPendingAction.ValueObjects
{
    /// <summary>
    /// Строго типізований ідентифікатор дочірньої сутності UserPendingAction.
    ///
    /// (Strongly typed identifier of the UserPendingAction child entity.)
    /// </summary>
    public sealed class UserPendingActionId : StronglyTypedId<Guid>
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
        private UserPendingActionId(Guid value)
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
        /// Новий ідентифікатор відкладеної дії користувача.
        ///
        /// (The new pending user action identifier.)
        /// </returns>
        internal static UserPendingActionId Create()
        {
            return new(Guid.CreateVersion7());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює ідентифікатор зі збереженого скалярного значення.
        ///
        /// (Restores the identifier from a persisted scalar value.)
        /// </summary>
        /// <param name="value">
        /// Збережене значення ідентифікатора.
        ///
        /// (The persisted identifier value.)
        /// </param>
        /// <returns>
        /// Відновлений ідентифікатор відкладеної дії користувача.
        ///
        /// (The restored pending user action identifier.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо збережене значення дорівнює Guid.Empty.
        ///
        /// (Thrown when the persisted value is Guid.Empty.)
        /// </exception>
        public static UserPendingActionId Restore(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw DomainDataInconsistencyException.Empty<UserPendingActionId>(nameof(value));
            }

            return new(value);
        }
        #endregion

        /// <summary>
        /// Повертає скалярне значення строго типізованого ідентифікатора.
        ///
        /// (Returns the scalar value of the strongly typed identifier.)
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
        public static implicit operator Guid(UserPendingActionId data)
            => data.Value;
    }
}
