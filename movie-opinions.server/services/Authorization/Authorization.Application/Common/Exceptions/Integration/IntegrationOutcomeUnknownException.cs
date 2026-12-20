namespace Authorization.Application.Common.Exceptions.Integration
{
    /// <summary>
    /// Представляє невідомий результат зовнішньої операції.
    ///
    /// (Represents an unknown external operation outcome.)
    /// </summary>
    /// <remarks>
    /// Отриманий виняток не доводить відсутності побічних ефектів. Стан зовнішнього сервісу потрібно встановити перед
    /// повтором або компенсацією.
    ///
    /// (The exception does not establish absence of side effects. External service state must be established before
    /// retry or compensation.)
    /// </remarks>
    public sealed class IntegrationOutcomeUnknownException : Exception
    {
        /// <summary>
        /// Назва сервісу, результат операції якого невідомий.
        ///
        /// (The service whose operation outcome is unknown.)
        /// </summary>
        public string ServiceName { get; }

        /// <summary>
        /// Назва операції з невідомим результатом.
        ///
        /// (The operation with an unknown outcome.)
        /// </summary>
        public string OperationName { get; }

        /// <summary>
        /// Ініціалізує виняток невідомого результату операції.
        ///
        /// (Initializes an unknown-operation-outcome exception.)
        /// </summary>
        /// <param name="serviceName">
        /// Назва зовнішнього сервісу.
        ///
        /// (The external service name.)
        /// </param>
        /// <param name="operationName">
        /// Назва зовнішньої операції.
        ///
        /// (The external operation name.)
        /// </param>
        /// <param name="innerException">
        /// Початковий виняток або null.
        ///
        /// (The original exception or null.)
        /// </param>
        public IntegrationOutcomeUnknownException(
            string serviceName,
            string operationName,
            Exception? innerException = null)
            : base(BuildMessage(serviceName, operationName), innerException)
        {
            ServiceName = serviceName;
            OperationName = operationName;
        }

        /// <summary>
        /// Формує діагностичний опис невідомого результату.
        ///
        /// (Builds the diagnostic unknown-outcome description.)
        /// </summary>
        /// <param name="serviceName">
        /// Назва зовнішнього сервісу.
        ///
        /// (The external service name.)
        /// </param>
        /// <param name="operationName">
        /// Назва зовнішньої операції.
        ///
        /// (The external operation name.)
        /// </param>
        /// <returns>
        /// Діагностичне повідомлення винятку.
        ///
        /// (The exception diagnostic message.)
        /// </returns>
        private static string BuildMessage(string serviceName, string operationName)
        {
            return $"The outcome of operation '{operationName}' " +
               $"in service '{serviceName}' could not be determined.";
        }
    }
}
