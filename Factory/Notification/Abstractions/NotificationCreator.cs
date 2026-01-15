namespace Factory.Notification.Abstractions;

internal abstract class NotificationCreator
{
  public void Notify(string message)
  {
    var notification = CreateNotification();
    notification.Send(message);
  }

  protected abstract INotification CreateNotification();
}
