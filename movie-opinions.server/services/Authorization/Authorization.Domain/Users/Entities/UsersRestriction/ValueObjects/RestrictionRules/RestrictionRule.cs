using Authorization.Domain.Common.Exceptions.DomainException;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Common.Results;
using Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Validation;

namespace Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules
{
    /// <summary>
    /// Представляє правило обмеження користувача,
    /// визначене назвою та тривалістю в хвилинах.
    ///
    /// (Represents a user restriction rule
    /// defined by its name and duration in minutes.)
    /// </summary>
    public sealed class RestrictionRule : ValueObject
    {
        /// <summary>
        /// Назва правила обмеження.
        ///
        /// (Name of the restriction rule.)
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Тривалість обмеження у хвилинах.
        ///
        /// (Duration of the restriction in minutes.)
        /// </summary>
        public int DurationMinutes { get; }

        /// <summary>
        /// Зберігає підготовлені значення без повторної валідації; перевірки виконує
        /// відповідна фабрика.
        ///
        /// (Stores prepared values without revalidating them; the corresponding factory
        /// performs validation.)
        /// </summary>
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        private RestrictionRule(string name, int durationMinutes)
        {
            Name = name;
            DurationMinutes = durationMinutes;
        }

        #region Creation
        /// <summary>
        /// Перевіряє вхідні дані та створює правило обмеження.
        ///
        /// (Validates the input and creates a restriction rule.)
        /// </summary>
        /// <param name="name">
        /// Назва правила обмеження.
        ///
        /// (The restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Тривалість обмеження у хвилинах.
        ///
        /// (The restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Успішний результат із правилом або помилка його валідації.
        ///
        /// (A successful result containing the restriction rule, or its validation error.)
        /// </returns>
        public static Result<RestrictionRule> Create(string name, int durationMinutes)
        {
            var failure = RestrictionRuleValidator.ValidateForError(OperationType.Create, name, durationMinutes);

            if (failure.IsInvalid)
            {
                return Result<RestrictionRule>.Failure(failure.Failure);
            }

            return Result<RestrictionRule>.Success(new RestrictionRule(name, durationMinutes));
        }
        #endregion

        #region Restoration
        /// <summary>
        /// Відновлює правило обмеження зі збережених значень.
        ///
        /// (Restores a restriction rule from persisted values.)
        /// </summary>
        /// <param name="name">
        /// Збережена назва правила.
        ///
        /// (The persisted restriction rule name.)
        /// </param>
        /// <param name="durationMinutes">
        /// Збережена тривалість у хвилинах.
        ///
        /// (The persisted restriction duration in minutes.)
        /// </param>
        /// <returns>
        /// Відновлене правило обмеження.
        ///
        /// (The restored restriction rule.)
        /// </returns>
        /// <exception cref="DomainDataInconsistencyException">
        /// Виникає, якщо збережені значення порушують правила RestrictionRule.
        ///
        /// (Thrown when the persisted values violate RestrictionRule validation rules.)
        /// </exception>
        public static RestrictionRule Restore(string name, int durationMinutes)
        {
            var failure = RestrictionRuleValidator.ValidateForException(OperationType.Restore, name, durationMinutes);

            if (failure.IsInvalid)
            {
                throw failure.Failure;
            }

            return new RestrictionRule(name, durationMinutes);
        }
        #endregion

        #region Equality
        /// <inheritdoc/>
        public override IEnumerable<object> GetEqualityComponents()
        {
            yield return Name;
            yield return DurationMinutes;
        }
        #endregion
    }
}
