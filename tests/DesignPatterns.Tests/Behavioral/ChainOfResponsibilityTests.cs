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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void HandlerRequiresANonemptyApprovalRole(string? role)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => new ApprovalHandler(role!, 100m));

        Assert.Equal("role", exception.ParamName);
    }

    [Fact]
    public void HandlerRejectsANegativeApprovalLimit()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new ApprovalHandler("Team Lead", -1m));

        Assert.Equal("limit", exception.ParamName);
    }

    [Fact]
    public void AHandlerWithoutApprovalAuthorityForwardsTheRequest()
    {
        var manager = new ApprovalHandler("Manager", 100m);
        var reviewer = new ApprovalHandler("Reviewer", 0m, manager);

        var approver = reviewer.Approve(10m);

        Assert.Equal("Manager", approver);
    }
}
