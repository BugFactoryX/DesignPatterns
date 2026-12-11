namespace DesignPatterns.Console.Patterns.Application.UnitOfWork;

public sealed class UnitOfWorkExample : ISynchronousPatternExample
{
    public string Name => "Unit of Work";

    public string Description => "Commit an order and its stock change together.";

    public string Scenario => "Recording orders against inventory";

    public PatternCategory Category => PatternCategory.Application;

    public void Run(Action<string> writeLine)
    {
        var store = new OrderStore(10);
        var work = new OrderUnitOfWork(store);

        work.Stage(new StockOrder(101, 3));
        writeLine($"Before commit: orders {store.Orders.Count}, stock {store.AvailableUnits} units");
        var committed = work.Commit();
        writeLine($"Commit succeeded: {committed}");
        writeLine($"After commit: orders {store.Orders.Count}, stock {store.AvailableUnits} units");

        work.Stage(new StockOrder(102, 2));
        work.Stage(new StockOrder(103, 8));
        var rejected = work.Commit();
        writeLine($"Second commit succeeded: {rejected}");
        work.Rollback();
        writeLine($"After rollback: orders {store.Orders.Count}, stock {store.AvailableUnits} units");
    }
}
