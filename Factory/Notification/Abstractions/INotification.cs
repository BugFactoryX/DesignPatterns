namespace Factory.Notification.Abstractions;

internal interface INotification
{
  void Send(string message);
}
