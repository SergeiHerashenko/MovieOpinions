using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Features.Authentication.SignIn.Response
{
    /// <summary>
    /// Об’єднує підтримані варіанти відповіді сценарію входу.
    ///
    /// (Wraps the supported sign-in workflow response variants.)
    /// </summary>
    /// <remarks>
    /// Відповідь із деталями бану або видалення має IsAuthenticated == false, хоча зовнішній Result може бути
    /// успішним.
    ///
    /// (A response with ban or deletion details has IsAuthenticated == false even when the enclosing Result is
    /// successful.)
    /// </remarks>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора користувача.
    ///
    /// (The scalar user-identifier value type.)
    /// </typeparam>
    public sealed class SignInResponse<TId>
    {
        /// <summary>
        /// Вказує, чи містить відповідь модель успішного входу з токенами.
        ///
        /// (Indicates whether the response contains a successful sign-in payload with tokens.)
        /// </summary>
        public bool IsAuthenticated => SignInResult is SuccessfulLogin<TId>;

        /// <summary>
        /// Конкретні дані успішного входу або відмови через стан облікового запису.
        ///
        /// (The concrete successful sign-in or account-state denial payload.)
        /// </summary>
        public ISignInResult<TId> SignInResult { get; }

        /// <summary>
        /// Зберігає конкретну модель результату входу.
        ///
        /// (Stores the concrete sign-in result model.)
        /// </summary>
        /// <param name="signInResult">
        /// Конкретна модель результату входу.
        ///
        /// (The concrete sign-in result model.)
        /// </param>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Модель результату дорівнює null.
        ///
        /// (The result model is null.)
        /// </exception>
        internal SignInResponse(ISignInResult<TId> signInResult)
        {
            if (signInResult is null)
            {
                throw ApplicationDataInconsistencyException.Empty<SignInResponse<TId>>(
                    nameof(signInResult),
                    OperationType.Create
                );
            }

            SignInResult = signInResult;
        }
    }

    /// <summary>
    /// Формує загальну відповідь входу з конкретної моделі результату.
    ///
    /// (Builds the sign-in response wrapper from a concrete result model.)
    /// </summary>
    public static class SignInResponse
    {
        /// <summary>
        /// Огортає конкретний результат входу у спільну модель відповіді.
        ///
        /// (Wraps a concrete sign-in result in the shared response model.)
        /// </summary>
        /// <typeparam name="TId">
        /// Тип скалярного значення ідентифікатора користувача.
        ///
        /// (The scalar user-identifier value type.)
        /// </typeparam>
        /// <param name="signInResult">
        /// Конкретна модель результату входу.
        ///
        /// (The concrete sign-in result model.)
        /// </param>
        /// <returns>
        /// Створена модель відповіді.
        ///
        /// (The created response model.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Модель результату дорівнює null.
        ///
        /// (The result model is null.)
        /// </exception>
        public static SignInResponse<TId> Create<TId>(ISignInResult<TId> signInResult)
        {
            return new(signInResult);
        }
    }
}
