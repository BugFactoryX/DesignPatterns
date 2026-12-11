namespace DesignPatterns.Tests.Behavioral;

public sealed class InterpreterTests
{
    [Fact]
    public void ProductInsideSumEvaluatesFirst()
    {
        IExpression expression = new SumExpression(
            new NumberExpression(2),
            new ProductExpression(new NumberExpression(3), new NumberExpression(4)));

        var result = expression.Evaluate();

        Assert.Equal(14, result);
    }

    [Fact]
    public void ChangingTreeStructureChangesGrouping()
    {
        IExpression expression = new ProductExpression(
            new SumExpression(new NumberExpression(2), new NumberExpression(3)),
            new NumberExpression(4));

        var result = expression.Evaluate();

        Assert.Equal(20, result);
    }

    [Fact]
    public void EvaluationReportsIntegerOverflow()
    {
        IExpression expression = new SumExpression(new NumberExpression(int.MaxValue), new NumberExpression(1));

        Assert.Throws<OverflowException>(() => expression.Evaluate());
    }
}
