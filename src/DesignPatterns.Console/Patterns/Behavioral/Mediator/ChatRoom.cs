namespace DesignPatterns.Console.Patterns.Behavioral.Mediator;

public sealed class ChatRoom : IChatMediator
{
    private readonly List<ChatMember> _members = [];

    public ChatMember Join(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (_members.Exists(member => string.Equals(member.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("That name is already in the room.", nameof(name));
        }

        var joined = new ChatMember(name, this);
        _members.Add(joined);
        return joined;
    }

    public void Send(ChatMember sender, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (!_members.Contains(sender))
        {
            throw new InvalidOperationException("Only a member of this room can send messages.");
        }

        foreach (var member in _members)
        {
            if (!ReferenceEquals(member, sender))
            {
                member.Receive(sender.Name, text);
            }
        }
    }
}
