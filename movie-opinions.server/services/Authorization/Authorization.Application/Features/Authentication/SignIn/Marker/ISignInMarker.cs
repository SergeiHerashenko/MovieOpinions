namespace Authorization.Application.Features.Authentication.SignIn.Marker
{
    /// <summary>
    /// Вибирає набір перевірок доступу для сценарію входу.
    ///
    /// (Selects the access-check steps for the sign-in workflow.)
    /// </summary>
    /// <remarks>
    /// Це маркер сценарію для узагальнених сервісів і DI, а не тип даних відповіді.
    ///
    /// (This is a workflow marker for generic services and dependency injection, rather than a response data type.)
    /// </remarks>
    public interface ISignInMarker
    {
    }
}
