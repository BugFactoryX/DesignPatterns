namespace Factory.Notification.Implementations;

internal class SmsNotification : INotification
{
  public void Send(string message)
  {
    Console.WriteLine($"Sms sent: {message}");
  }
}
