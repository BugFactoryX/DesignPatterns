namespace DesignPatterns.Console.Patterns.Integration.TransactionalInbox;

public enum InboxOutcome
{
    Applied,
    Duplicate,
    InsufficientStock
}
