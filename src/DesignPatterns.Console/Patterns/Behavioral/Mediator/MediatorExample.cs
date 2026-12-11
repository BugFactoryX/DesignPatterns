namespace DesignPatterns.Console.Patterns.Behavioral.Mediator;

public sealed class MediatorExample : ISynchronousPatternExample
{
    public string Name => "Mediator";

    public string Description => "Routes messages through a chat room so participants can communicate without peer dependencies.";

    public PatternCategory Category => PatternCategory.Behavioral;

    public string Scenario => "Chat room communication";

    public void Run(Action<string> writeLine)
    {
        var room = new ChatRoom();
        var alice = room.Join("Alice");
        var bob = room.Join("Bob");
        var carol = room.Join("Carol");

        alice.Send("Hello, room!");
        bob.Send("Welcome, Alice!");

        foreach (var member in new[] { alice, bob, carol })
        {
            foreach (var message in member.Messages)
            {
                writeLine($"{member.Name} received: {message}");
            }
        }
    }
}
