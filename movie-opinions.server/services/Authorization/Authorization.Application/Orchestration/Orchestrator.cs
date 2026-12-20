using Authorization.Application.Abstractions.Orchestrator;
using Authorization.Application.Common.Exceptions.ApplicationException;
using Authorization.Application.Common.Exceptions.Integration;
using Authorization.Application.Orchestration.Errors;
using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Results;
using Microsoft.Extensions.Logging;

namespace Authorization.Application.Orchestration
{
    /// <summary>
    /// Виконує упорядковані зовнішні кроки прикладного сценарію
    /// та координує компенсацію підтверджено успішних кроків.
    ///
    /// (Executes ordered external workflow steps a
    /// nd coordinates compensation of confirmed successful steps.)
    /// </summary>
    /// <typeparam name="TContext">
    /// Тип контексту оркестрованого сценарію.
    ///
    /// (The orchestrated workflow context type.)
    /// </typeparam>
    /// <remarks>
    /// При підтвердженій відмові попередні успішні кроки компенсуються у зворотному порядку.
    /// Невідомий результат зовнішнього виклику повертається як RecoveryRequired без сліпої компенсації.
    /// Оркестратор не зберігає довготривалий стан відновлення.
    ///
    /// (For a confirmed rejection, previously successful steps are compensated in reverse order.
    /// An unknown external call outcome returns RecoveryRequired without blind compensation.
    /// The orchestrator does not persist durable recovery state.)
    /// </remarks>
    public sealed class Orchestrator<TContext> : IOrchestrator<TContext>
    {
        private static readonly TimeSpan CompensationTimeout = TimeSpan.FromSeconds(15);

        private readonly IReadOnlyList<IOrchestratorStep<TContext>> _steps;
        private readonly ILogger<Orchestrator<TContext>> _logger;

        /// <summary>
        /// Приймає зареєстровані кроки, фіксує їх упорядковану колекцію та перевіряє її наявність.
        ///
        /// (Accepts registered steps, materializes their ordered collection, and checks that it is not empty.)
        /// </summary>
        /// <param name="steps">
        /// Зареєстровані кроки для поточного типу контексту.
        ///
        /// (The registered steps for the current context type.)
        /// </param>
        /// <param name="logger">
        /// Журнал діагностичної інформації операції.
        ///
        /// (The operation diagnostics logger.)
        /// </param>
        /// <remarks>
        /// Залежність надходить із DI як IEnumerable; перевіряється та виконується один матеріалізований список.
        ///
        /// (The dependency is supplied by DI as IEnumerable; a single materialized list is checked and executed.)
        /// </remarks>
        /// <exception cref="ApplicationDataInconsistencyException">
        /// Колекція зареєстрованих кроків порожня.
        ///
        /// (The registered step collection is empty.)
        /// </exception>
        public Orchestrator(
            IEnumerable<IOrchestratorStep<TContext>> steps,
            ILogger<Orchestrator<TContext>> logger)
        {
            _steps = steps.OrderBy(s => s.Order).ToArray();
            _logger = logger;

            if (_steps.Count == 0)
            {
                throw ApplicationDataInconsistencyException.Empty<Orchestrator<TContext>>(
                    nameof(_steps),
                    OperationType.Create,
                    $"No orchestration steps registered for context '{typeof(TContext).Name}'."
                );
            }
        }

        /// <summary>
        /// Послідовно виконує кроки та визначає підсумок виконання або компенсації.
        ///
        /// (Executes steps sequentially and determines the execution or compensation outcome.)
        /// </summary>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Результат оркестрації з ознакою успіху, компенсації або потреби відновлення.
        ///
        /// (The orchestration outcome indicating success, compensation, or required recovery.)
        /// </returns>
        /// <remarks>
        /// Для підтвердженої відмови компенсація отримує окремий 15-секундний бюджет,
        /// незалежний від токена прямого виконання.
        /// Невідомий результат не підтверджує відсутність побічних ефектів;
        /// інші неочікувані винятки прямого виконання виходять вище.
        ///
        /// (For a confirmed rejection, compensation receives a separate 15-second
        /// budget independent of the forward execution token.
        /// An unknown outcome does not establish absence of side effects;
        /// other unexpected forward execution exceptions propagate.)
        /// </remarks>
        public async Task<OrchestrationResult> RunIntegrationsAsync(
            TContext context,
            CancellationToken cancellationToken = default)
        {
            var executeSteps = new Stack<IOrchestratorStep<TContext>>();

            foreach (var step in _steps)
            {
                Result stepResult;

                try
                {
                    stepResult = await step.ExecuteAsync(context, cancellationToken);
                }
                catch (IntegrationOutcomeUnknownException exception)
                {
                    _logger.LogCritical(
                        exception,
                        "Orchestration step outcome is unknown. " +
                        "StepName: {StepName}, ContextType: {ContextType}, " +
                        "ServiceName: {ServiceName}, OperationName: {OperationName}, " +
                        "CompletedSteps: {CompletedSteps}.",
                        step.GetType().Name,
                        typeof(TContext).Name,
                        exception.ServiceName,
                        exception.OperationName,
                        executeSteps.Count
                    );

                    return OrchestrationResult.RecoveryRequired(
                        new[] { OrchestratorErrors.IntegrationOutcomeUnknown<Orchestrator<TContext>>() },
                        Array.Empty<Error>()
                    );
                }

                if (stepResult.IsFailure)
                {
                    _logger.LogWarning(
                        "Orchestration step failed. StepName: {StepName}, ContextType: {ContextType}, " +
                        "CompletedSteps: {CompletedSteps}, ErrorCodes: {ErrorCodes}.",
                        step.GetType().Name,
                        typeof(TContext).Name,
                        executeSteps.Count,
                        string.Join(", ", stepResult.Errors.Select(error => error.Code).Distinct())
                    );

                    using var compensationCancellation = new CancellationTokenSource(CompensationTimeout);

                    var compensationErrors = await RollbackStepsAsync(
                        executeSteps,
                        context,
                        compensationCancellation.Token
                    );

                    if (compensationErrors.Count > 0)
                    {
                        return OrchestrationResult.RecoveryRequired(stepResult.Errors, compensationErrors);
                    }

                    return OrchestrationResult.FailedAndCompensated(stepResult.Errors);
                }

                executeSteps.Push(step);
            }

            return OrchestrationResult.Success();
        }

        /// <summary>
        /// Послідовно компенсує підтверджено успішні кроки у зворотному порядку виконання.
        ///
        /// (Sequentially compensates confirmed successful steps in reverse execution order.)
        /// </summary>
        /// <param name="executedSteps">
        /// Стек підтверджено успішних кроків.
        ///
        /// (The stack of confirmed successful steps.)
        /// </param>
        /// <param name="context">
        /// Контекст виконання сценарію.
        ///
        /// (The workflow execution context.)
        /// </param>
        /// <param name="cancellationToken">
        /// Токен скасування операції.
        ///
        /// (The operation cancellation token.)
        /// </param>
        /// <returns>
        /// Колекція помилок спроб компенсації; порожня при підтвердженому успіху всіх виконаних компенсацій.
        ///
        /// (The compensation attempt errors, empty when all attempted compensations succeed.)
        /// </returns>
        /// <remarks>
        /// Помилки та винятки окремого rollback фіксуються, а цикл переходить до наступного кроку.
        /// Обмеження часу діє кооперативно через cancellation token.
        ///
        /// (Individual rollback failures and exceptions are recorded and the loop advances to the next step.
        /// Time limiting is cooperative through the cancellation token.)
        /// </remarks>
        private async Task<IReadOnlyCollection<Error>> RollbackStepsAsync(
            Stack<IOrchestratorStep<TContext>> executedSteps,
            TContext context,
            CancellationToken cancellationToken = default)
        {
            var compensationErrors = new List<Error>();

            while (executedSteps.Count > 0)
            {
                var step = executedSteps.Pop();

                try
                {
                    var rollbackResult = await step.RollbackAsync(context, cancellationToken);

                    if (rollbackResult.IsFailure)
                    {
                        _logger.LogError(
                            "Orchestration compensation failed. StepName: {StepName}, ContextType: {ContextType}, " +
                            "ErrorCodes: {ErrorCodes}.",
                            step.GetType().Name,
                            typeof(TContext).Name,
                            string.Join(", ", rollbackResult.Errors.Select(error => error.Code).Distinct())
                        );

                        compensationErrors.AddRange(rollbackResult.Errors);
                    }
                }
                catch (Exception exception)
                {
                    _logger.LogCritical(
                        exception,
                        "Saga rollback failed at step {StepName} for workflow context {ContextType}!",
                        step.GetType().Name,
                        typeof(TContext).Name
                    );

                    compensationErrors.Add(OrchestratorErrors.CompensationError<Orchestrator<TContext>>());
                }
            }

            return compensationErrors.AsReadOnly();
        }
    }
}
