using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds.Errors;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects.UserPasswordResetIds
{
    /// <summary>
    /// Типізований ідентифікатор запису скидання пароля користувача.
    ///
    /// (Strongly typed identifier of a user password reset record.)
    /// </summary>
    public sealed class UserPasswordResetId : StronglyTypedId<Guid>
    {
        /// <summary>
        /// Значення ідентифікатора запису скидання пароля.
        ///
        /// (Password reset record identifier value.)
        /// </summary>
        public override Guid Value { get; }

        /// <summary>
        /// Зберігає попередньо перевірене значення ідентифікатора.
        ///
        /// (Stores the previously validated identifier value.)
        /// </summary>
        /// <param name="value">
        /// Непорожнє значення ідентифікатора.
        ///
        /// (Non-empty identifier value.)
        /// </param>
        private UserPasswordResetId(Guid value)
        {
            Value = value;
        }

        #region Creation
        /// <summary>
        /// Генерує новий типізований ідентифікатор на основі UUID версії 7.
        ///
        /// (Generates a new strongly typed identifier based on a version 7 UUID.)
        /// </summary>
        /// <returns>
        /// Новий ідентифікатор запису скидання пароля.
        ///
        /// (New password reset record identifier.)
        /// </returns>
        internal static UserPasswordResetId Create()
        {
            return new UserPasswordResetId(Guid.CreateVersion7());
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює типізований ідентифікатор зі збереженого непорожнього значення Guid.
        ///
        /// (Restores the strongly typed identifier from a stored non-empty Guid value.)
        /// </summary>
        /// <remarks>
        /// Версія збереженого UUID не обмежується версією 7.
        ///
        /// (The stored UUID is not restricted to version 7.)
        /// </remarks>
        /// <param name="value">
        /// Збережене значення ідентифікатора.
        ///
        /// (Stored identifier value.)
        /// </param>
        /// <returns>
        /// Відновлений типізований ідентифікатор.
        ///
        /// (Restored strongly typed identifier.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Передано Guid.Empty.
        ///
        /// (Guid.Empty is supplied.)
        /// </exception>
        public static UserPasswordResetId Restore(Guid value)
        {
            if (value == Guid.Empty)
                throw DomainDataInconsistencyException.Empty<UserPasswordResetId>(nameof(value));

            return new(value);
        }
        #endregion

        #region Parse
        /// <summary>
        /// Перетворює зовнішнє значення Guid у типізований ідентифікатор скидання пароля.
        ///
        /// (Converts an externally supplied Guid to a strongly typed password reset identifier.)
        /// </summary>
        /// <remarks>
        /// Версія UUID не обмежується версією 7.
        ///
        /// (The UUID version is not restricted to version 7.)
        /// </remarks>
        /// <param name="value">
        /// Вхідне значення ідентифікатора.
        ///
        /// (The supplied identifier value.)
        /// </param>
        /// <returns>
        /// Типізований ідентифікатор або очікувана помилка для Guid.Empty.
        ///
        /// (The strongly typed identifier or an expected error for Guid.Empty.)
        /// </returns>
        public static Result<UserPasswordResetId> Parse(Guid value)
        {
            if (value == Guid.Empty)
            {
                return Result<UserPasswordResetId>.Failure(UserPasswordResetIdErrors.Empty<UserPasswordResetId>());
            }

            return Result<UserPasswordResetId>.Success(new(value));
        }
        #endregion

        /// <summary>
        /// Повертає значення Guid типізованого ідентифікатора.
        ///
        /// (Returns the Guid value of the strongly typed identifier.)
        /// </summary>
        /// <param name="data">
        /// Ненульовий типізований ідентифікатор.
        ///
        /// (Non-null strongly typed identifier.)
        /// </param>
        /// <returns>
        /// Значення властивості Value.
        ///
        /// (The Value property value.)
        /// </returns>
        public static implicit operator Guid(UserPasswordResetId data)
            => data.Value;
    }
}
