namespace DesignPatterns.Console.Patterns.Integration.Saga;

public sealed record SagaResult(SagaStep? FailedStep, IReadOnlyList<SagaStep> CompletedSteps,
    IReadOnlyList<CompensationAttempt> Compensations)
{
    public bool NeedsAttention => Compensations.Any(attempt => !attempt.Succeeded);
}
