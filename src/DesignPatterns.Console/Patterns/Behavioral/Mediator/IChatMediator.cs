namespace DesignPatterns.Console.Patterns.Behavioral.Mediator;

public interface IChatMediator
{
    void Send(ChatMember sender, string text);
}
