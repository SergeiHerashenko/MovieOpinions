using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Services.AccessServices.Models
{
    /// <summary>
    /// Містить деталі бану та залишок часу його дії.
    ///
    /// (Contains ban details and its remaining duration.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    public sealed class BannedUserDetails<TId> : IUserAccessDetails<TId>
    {
        /// <summary>
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Прикладні дані обмежень у сесії бану.
        ///
        /// (The application restriction details in the ban session.)
        /// </summary>
        public IReadOnlyCollection<RestrictionDetails> UserRestrictions { get; }

        /// <summary>
        /// Час, що залишився до завершення бану.
        ///
        /// (The time remaining until the ban ends.)
        /// </summary>
        public TimeSpan RemainingTime { get; }

        /// <summary>
        /// Зберігає дані заповненої моделі бану.
        ///
        /// (Stores the populated ban details.)
        /// </summary>
        /// <param name="userId">
        /// Скалярний ідентифікатор користувача.
        ///
        /// (The scalar user identifier.)
        /// </param>
        /// <param name="userRestrictions">
        /// Прикладні дані обмежень у сесії бану.
        ///
        /// (The application restriction details in the ban session.)
        /// </param>
        /// <param name="remainingTime">
        /// Час, що залишився до завершення бану.
        ///
        /// (The time remaining until the ban ends.)
        /// </param>
        internal BannedUserDetails(
            TId userId,
            IReadOnlyCollection<RestrictionDetails> userRestrictions,
            TimeSpan remainingTime)
        {
            UserId = userId;
            UserRestrictions = userRestrictions;
            RemainingTime = remainingTime;
        }
    }

    /// <summary>
    /// Формує прикладну модель деталей бану.
    ///
    /// (Builds the application ban-details model.)
    /// </summary>
    public static class BannedUserDetails
    {
        /// <summary>
        /// Проєктує доменні обмеження в окремі прикладні моделі.
        ///
        /// (Projects domain restrictions into separate application models.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип скалярного значення ідентифікатора.
        ///
        /// (The scalar identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор користувача.
        ///
        /// (The strongly typed user identifier.)
        /// </param>
        /// <param name="userRestrictions">
        /// Доменні обмеження, що належать сесії бану.
        ///
        /// (The domain restrictions belonging to the ban session.)
        /// </param>
        /// <param name="remainingTime">
        /// Час, що залишився до завершення бану.
        ///
        /// (The time remaining until the ban ends.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        /// <remarks>
        /// Матеріалізує деталі без збереження посилань на доменні сутності.
        ///
        /// (Materializes the details without retaining references to domain
        /// entities.)
        /// </remarks>
        public static BannedUserDetails<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            IEnumerable<UserRestriction> userRestrictions,
            TimeSpan remainingTime)
        {
            var restrictions = userRestrictions
                .Select(restriction => RestrictionDetails.Create(
                    restriction.RestrictionRule.Name,
                    restriction.RestrictionRule.DurationMinutes,
                    restriction.Reason)
                )
                .ToArray();

            return new(aggregateId.Value, restrictions, remainingTime);
        }
    }
}
