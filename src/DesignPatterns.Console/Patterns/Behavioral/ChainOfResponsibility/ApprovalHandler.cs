namespace DesignPatterns.Console.Patterns.Behavioral.ChainOfResponsibility;

public sealed class ApprovalHandler(string role, decimal limit, ApprovalHandler? next = null)
{
    public string? Approve(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        return amount <= limit ? role : next?.Approve(amount);
    }
}
