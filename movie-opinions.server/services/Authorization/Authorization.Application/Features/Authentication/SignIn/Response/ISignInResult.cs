namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Визначає спільний ідентифікатор користувача для варіантів відповіді входу.
    ///
    /// (Defines the common user identifier for sign-in response variants.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public interface ISignInResult<TId>
    {
        /// <summary>
        /// Ідентифікатор користувача у скалярному вигляді.
        ///
        /// (The user identifier as a scalar value.)
        /// </summary>
        TId UserId { get; }
    }
}
