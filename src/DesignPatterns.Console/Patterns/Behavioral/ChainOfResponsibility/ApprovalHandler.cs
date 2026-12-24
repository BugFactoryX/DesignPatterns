namespace DesignPatterns.Console.Patterns.Behavioral.ChainOfResponsibility;

public sealed class ApprovalHandler
{
    private readonly string _role;
    private readonly decimal _limit;
    private readonly ApprovalHandler? _next;

    public ApprovalHandler(string role, decimal limit, ApprovalHandler? next = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        _role = role;
        _limit = limit;
        _next = next;
    }

    public string? Approve(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        return amount <= _limit ? _role : _next?.Approve(amount);
    }
}
