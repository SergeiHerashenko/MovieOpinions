using Authorization.Application.Services.Access.Models;
using Authorization.Domain.Common.Models;
using Authorization.Domain.Users.Entities.UsersRestriction;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Містить дані відмови у вході через чинний бан.
    ///
    /// (Contains sign-in denial details for an active ban.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public sealed class BannedLogin<TId> : ISignInResult<TId>, IAccessDetails
    {
        /// <summary>
        /// Ідентифікатор користувача у скалярному вигляді.
        ///
        /// (The user identifier as a scalar value.)
        /// </summary>
        public TId UserId { get; }

        /// <summary>
        /// Обмеження бану, передані у відповідь перевіркою доступу.
        ///
        /// (The ban restrictions supplied by the access check.)
        /// </summary>
        public IEnumerable<UserRestriction> UserRestrictions { get; }

        /// <summary>
        /// Залишок тривалості бану на момент перевірки доступу.
        ///
        /// (The remaining ban duration at the time of the access check.)
        /// </summary>
        public TimeSpan RemainingTime { get; }

        /// <summary>
        /// Зберігає ідентифікатор, обмеження та залишок часу бану.
        ///
        /// (Stores the user identifier, restrictions, and remaining ban duration.)
        /// </summary>
        /// <param name="userId">
        /// Ідентифікатор користувача.
        ///
        /// (The user identifier.)
        /// </param>
        /// <param name="userRestrictions">
        /// Обмеження бану, відібрані викликачем.
        ///
        /// (The ban restrictions selected by the caller.)
        /// </param>
        /// <param name="remainingTime">
        /// Залишок часу дії бану на момент перевірки.
        ///
        /// (The remaining ban duration at the time of the check.)
        /// </param>
        internal BannedLogin(
            TId userId,
            IEnumerable<UserRestriction> userRestrictions,
            TimeSpan remainingTime)
        {
            UserId = userId;
            UserRestrictions = userRestrictions;
            RemainingTime = remainingTime;
        }
    }

    /// <summary>
    /// Формує модель входу, забороненого через бан.
    ///
    /// (Builds an active-ban sign-in response model.)
    /// </summary>
    public static class BannedLogin
    {
        /// <summary>
        /// Формує дані бану, переносячи скалярне значення ідентифікатора користувача.
        ///
        /// (Builds ban details by extracting the scalar user identifier.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип скалярного значення ідентифікатора користувача.
        ///
        /// (The scalar user-identifier value type.)
        /// </typeparam>
        /// <param name="aggregateId">
        /// Типізований ідентифікатор користувача, з якого береться скалярне значення.
        ///
        /// (The strongly typed user identifier whose scalar value is extracted.)
        /// </param>
        /// <param name="userRestrictions">
        /// Обмеження бану, відібрані викликачем.
        ///
        /// (The ban restrictions selected by the caller.)
        /// </param>
        /// <param name="remainingTime">
        /// Залишок часу дії бану на момент перевірки.
        ///
        /// (The remaining ban duration at the time of the check.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        public static BannedLogin<TId> Create<TId>(
            StronglyTypedId<TId> aggregateId,
            IEnumerable<UserRestriction> userRestrictions,
            TimeSpan remainingTime)
        {
            return new(
                aggregateId.Value,
                userRestrictions,
                remainingTime
            );
        }
    }
}
