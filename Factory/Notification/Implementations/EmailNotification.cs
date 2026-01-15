namespace Factory.Notification.Implementations;

internal class EmailNotification : INotification
{
  public void Send(string message)
  {
    Console.WriteLine($"Email sent: {message}");
  }
}
