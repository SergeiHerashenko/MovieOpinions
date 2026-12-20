namespace Authorization.Application.Common.Exceptions.Integration
{
    public sealed class IntegrationOutcomeUnknownException : Exception
    {
        public string ServiceName { get; }

        public string OperationName { get; }

        public IntegrationOutcomeUnknownException(
            string serviceName,
            string operationName,
            Exception? innerException = null)
            : base(BuildMessage(serviceName, operationName), innerException)
        {
            ServiceName = serviceName;
            OperationName = operationName;
        }

        private static string BuildMessage(string serviceName, string operationName)
        {
            return $"The outcome of operation '{operationName}' " +
               $"in service '{serviceName}' could not be determined.";
        }
    }
}
