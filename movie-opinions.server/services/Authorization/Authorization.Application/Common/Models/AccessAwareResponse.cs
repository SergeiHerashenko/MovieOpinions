using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Services.AccessServices.Models.Interfaces;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Models
{
    /// <summary>
    /// Представляє успішну відповідь або відмову в доступі з деталями.
    ///
    /// (Represents a successful response or access denial with details.)
    /// </summary>
    /// <typeparam name="TId">
    /// Тип скалярного значення ідентифікатора.
    ///
    /// (The scalar identifier value type.)
    /// </typeparam>
    /// <typeparam name="TSuccess">
    /// Тип даних успішної операції конкретного сценарію.
    ///
    /// (The workflow-specific successful operation data type.)
    /// </typeparam>
    /// <remarks>
    /// У сценаріях з Result зовнішній Success може містити DeniedResponse.
    /// Споживач має розрізняти фактичні типи відповіді.
    ///
    /// (In Result-based workflows, outer Success may contain DeniedResponse.
    /// Consumers must distinguish the actual response types.)
    /// </remarks>
    public abstract class AccessAwareResponse<TId, TSuccess>
    {
        /// <summary>
        /// Обмежує створення підтипів вкладеними моделями відповіді.
        ///
        /// (Restricts subtype creation to the nested response models.)
        /// </summary>
        private AccessAwareResponse() { }

        /// <summary>
        /// Містить дані успішного виконання сценарію.
        ///
        /// (Contains the successful workflow data.)
        /// </summary>
        public sealed class SuccessResponse : AccessAwareResponse<TId, TSuccess>
        {
            /// <summary>
            /// Дані успішної операції.
            ///
            /// (The successful operation data.)
            /// </summary>
            public TSuccess Details { get; }

            /// <summary>
            /// Створює відповідь з обов’язковими даними успіху.
            ///
            /// (Creates a response with the required success data.)
            /// </summary>
            /// <param name="details">
            /// Дані успішної операції.
            ///
            /// (The successful operation data.)
            /// </param>
            /// <exception cref="ApplicationDataInconsistencyException">
            /// Не передано дані успіху.
            ///
            /// (The success data was not supplied.)
            /// </exception>
            internal SuccessResponse(TSuccess details)
            {
                if (details is null)
                {
                    throw ApplicationDataInconsistencyException.Empty<SuccessResponse>(
                        nameof(details),
                        OperationType.Create
                    );
                }

                Details = details;
            }
        }

        /// <summary>
        /// Містить помилки та додаткові деталі відмови в доступі.
        ///
        /// (Contains errors and additional access-denial details.)
        /// </summary>
        public sealed class DeniedResponse : AccessAwareResponse<TId, TSuccess>
        {
            /// <summary>
            /// Власна колекція діагностичних помилок відмови.
            ///
            /// (The response-owned collection of diagnostic denial errors.)
            /// </summary>
            public IReadOnlyCollection<Error> Errors { get; }

            /// <summary>
            /// Додаткові дані відмови в доступі.
            ///
            /// (Additional access-denial details.)
            /// </summary>
            public IAccessDetails<TId> Details { get; }

            /// <summary>
            /// Створює відмову з непорожньою колекцією помилок та деталями.
            ///
            /// (Creates a denial with a nonempty error collection and details.)
            /// </summary>
            /// <param name="errors">
            /// Колекція діагностичних помилок.
            ///
            /// (The collection of diagnostic errors.)
            /// </param>
            /// <param name="details">
            /// Додаткові дані відмови в доступі.
            ///
            /// (Additional access-denial details.)
            /// </param>
            /// <remarks>
            /// Копіює помилки у колекцію лише для читання.
            ///
            /// (Copies errors into a read-only collection.)
            /// </remarks>
            /// <exception cref="ApplicationDataInconsistencyException">
            /// Деталі відсутні або колекція помилок відсутня, порожня чи
            /// містить null.
            ///
            /// (Details are missing or the error collection is missing, empty,
            /// or contains null.)
            /// </exception>
            internal DeniedResponse(IReadOnlyCollection<Error> errors, IAccessDetails<TId> details)
            {
                if (errors is null || errors.Count == 0)
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(errors),
                        OperationType.Create
                    );
                }

                if (errors.Any(error => error is null))
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(errors),
                        OperationType.Create,
                        "The error collection contains a null entry."
                    );
                }

                if (details is null)
                {
                    throw ApplicationDataInconsistencyException.Empty<DeniedResponse>(
                        nameof(details),
                        OperationType.Create
                    );
                }

                Errors = Array.AsReadOnly(errors.ToArray());
                Details = details;
            }
        }

        /// <summary>
        /// Формує відповідь про успішну операцію.
        ///
        /// (Creates a successful operation response.)
        /// </summary>
        /// <param name="success">
        /// Дані успішної операції.
        ///
        /// (The successful operation data.)
        /// </param>
        /// <returns>
        /// Модель SuccessResponse.
        ///
        /// (A SuccessResponse model.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Не передано дані успіху.
        ///
        /// (The success data was not supplied.)
        /// </exception>
        public static AccessAwareResponse<TId, TSuccess> Success(TSuccess success)
            => new SuccessResponse(success);
        /// <summary>
        /// Формує відповідь про відмову в доступі.
        ///
        /// (Creates an access-denial response.)
        /// </summary>
        /// <param name="errors">
        /// Колекція діагностичних помилок.
        ///
        /// (The collection of diagnostic errors.)
        /// </param>
        /// <param name="details">
        /// Додаткові дані відмови в доступі.
        ///
        /// (Additional access-denial details.)
        /// </param>
        /// <returns>
        /// Модель DeniedResponse.
        ///
        /// (A DeniedResponse model.)
        /// </returns>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Деталі відсутні або колекція помилок відсутня, порожня чи містить
        /// null.
        ///
        /// (Details are missing or the error collection is missing, empty, or
        /// contains null.)
        /// </exception>
        public static AccessAwareResponse<TId, TSuccess> Denied(
            IReadOnlyCollection<Error> errors,
            IAccessDetails<TId> details)
            => new DeniedResponse(errors, details);
    }
}
