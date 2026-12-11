namespace DesignPatterns.Console.Patterns.Application.Repository;

public interface IOrderRepository
{
    DispatchOrder? Find(int orderNumber);

    void Save(DispatchOrder order);
}
