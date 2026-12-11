namespace DesignPatterns.Console.Patterns.Integration.Saga;

public sealed record CompensationAttempt(SagaCompensation Action, bool Succeeded);
