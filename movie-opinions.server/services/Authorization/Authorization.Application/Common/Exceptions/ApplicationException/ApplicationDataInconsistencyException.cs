using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;

namespace Authorization.Application.Common.Exceptions.ApplicationException
{
    public sealed class ApplicationDataInconsistencyException : BaseException<ApplicationExceptionCode>
    {
        private ApplicationDataInconsistencyException(
            ApplicationExceptionCode exceptionCode,
            ExceptionType exceptionType,
            string message,
            IReadOnlyDictionary<string, object> context,
            Exception? innerException = null)
            : base(exceptionCode, exceptionType, message, context, innerException) { }

        #region Helpers
        private static Dictionary<string, object> BuildContext<TType>(
            string fieldName,
            OperationType operationType,
            IReadOnlyDictionary<string, object>? context = null)
        {
            var data = new Dictionary<string, object>()
            {
                ["Layer"] = "Application",
                ["Type"] = typeof(TType).Name,
                ["Field"] = fieldName,
                ["Operation"] = operationType.ToString()
            };

            if (context is null)
            {
                return data;
            }

            foreach (var (key, value) in context)
            {
                data[$"Custom_{key}"] = value;
            }

            return data;
        }
        #endregion

        #region Empty
        public static ApplicationDataInconsistencyException Empty<TType>(
            string fieldName,
            OperationType operationType,
            string? message = null,
            IReadOnlyDictionary<string, object>? context = null,
            Exception? innerException = null)
        {
            var data = BuildContext<TType>(fieldName, operationType, context);

            var errorMessage = message ?? BuildEmptyMessage<TType>(fieldName, operationType);

            return new(
                ApplicationExceptionCodes.ApplicationDataInconsistency.EmptyValue,
                ExceptionType.DataInconsistency,
                errorMessage,
                data,
                innerException
            );
        }

        private static string BuildEmptyMessage<TType>(string fieldName, OperationType operationType)
        {
            return $"An error occurred during the '{operationType}' operation. The field '{fieldName}' " +
                $"in type '{typeof(TType).Name}' is empty!";
        }
        #endregion
    }
}
