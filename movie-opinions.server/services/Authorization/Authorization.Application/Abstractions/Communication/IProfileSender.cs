using Authorization.Application.Contracts.Profiles;
using Authorization.Domain.Results;

namespace Authorization.Application.Abstractions.Communication
{
    /// <summary>
    /// Визначає передавання запитів створення та видалення профілю до сервісу профілів.
    ///
    /// (Defines submission of profile creation and deletion requests to the profile service.)
    /// </summary>
    public interface IProfileSender
    {
        /// <summary>
        /// Передає запит на створення профілю за авторизаційними даними користувача.
        ///
        /// (Submits a profile creation request using the user’s authorization data.)
        /// </summary>
        Task<Result> SendCreateProfileRequestAsync<TId>(
            CreateProfileRequest<TId> profileCommand,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Передає запит на видалення профілю; цей самий метод використовується для компенсації створення.
        ///
        /// (Submits a profile deletion request; the same method is used to compensate profile creation.)
        /// </summary>
        Task<Result> SendDeleteProfileRequestAsync<TId>(
            DeleteProfileRequest<TId> profileCommand,
            CancellationToken cancellationToken = default);
    }
}
