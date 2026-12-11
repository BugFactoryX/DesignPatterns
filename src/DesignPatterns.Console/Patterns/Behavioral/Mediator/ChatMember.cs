namespace DesignPatterns.Console.Patterns.Behavioral.Mediator;

public sealed class ChatMember
{
    private readonly IChatMediator _mediator;
    private readonly List<string> _messages = [];

    public ChatMember(string name, IChatMediator mediator)
    {
        Name = name;
        _mediator = mediator;
        Messages = _messages.AsReadOnly();
    }

    public string Name { get; }

    public IReadOnlyList<string> Messages { get; }

    public void Send(string text) => _mediator.Send(this, text);

    internal void Receive(string sender, string text) => _messages.Add($"{sender}: {text}");
}
