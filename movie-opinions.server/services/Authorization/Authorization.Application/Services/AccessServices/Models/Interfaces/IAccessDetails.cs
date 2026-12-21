namespace Authorization.Application.Services.AccessServices.Models.Interfaces
{
    /// <summary>
    /// Позначає модель додаткових деталей перевірки доступу.
    ///
    /// (Marks a model carrying additional access-check details.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    /// <remarks>
    /// Охоплює також модель відсутності деталей, без вимоги мати UserId.
    ///
    /// (Also covers the no-details model without requiring a UserId.)
    /// </remarks>
    public interface IAccessDetails<TId>
    {

    }
}
