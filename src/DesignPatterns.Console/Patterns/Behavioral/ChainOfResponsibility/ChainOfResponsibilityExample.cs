namespace DesignPatterns.Console.Patterns.Behavioral.ChainOfResponsibility;

public sealed class ChainOfResponsibilityExample : ISynchronousPatternExample
{
    public string Name => "Chain of Responsibility";

    public string Description => "Passes an approval request along linked handlers until one can decide.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Expense approvals";

    public void Run(Action<string> writeLine)
    {
        var director = new ApprovalHandler("Director", 5000m);
        var manager = new ApprovalHandler("Manager", 1000m, director);
        var teamLead = new ApprovalHandler("Team Lead", 100m, manager);

        foreach (var amount in new[] { 80m, 450m, 2500m, 8000m })
        {
            var approver = teamLead.Approve(amount);
            var outcome = approver is null ? "No handler can approve" : $"Approved by {approver}";
            writeLine(FormattableString.Invariant($"{amount:0} EUR: {outcome}"));
        }
    }
}
