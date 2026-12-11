namespace DesignPatterns.Tests.Behavioral;

public sealed class ChainOfResponsibilityTests
{
    [Theory]
    [InlineData(100, "Team Lead")]
    [InlineData(101, "Manager")]
    [InlineData(2500, "Director")]
    [InlineData(8000, null)]
    public void FirstEligibleHandlerApprovesOrTheChainDeclines(int amount, string? expectedApprover)
    {
        var director = new ApprovalHandler("Director", 5000m);
        var manager = new ApprovalHandler("Manager", 1000m, director);
        var teamLead = new ApprovalHandler("Team Lead", 100m, manager);

        var approver = teamLead.Approve(amount);

        Assert.Equal(expectedApprover, approver);
    }

    [Fact]
    public void InvalidAmountIsRejected()
    {
        var chain = new ApprovalHandler("Team Lead", 100m);

        Assert.Throws<ArgumentOutOfRangeException>(() => chain.Approve(0m));
    }
}
