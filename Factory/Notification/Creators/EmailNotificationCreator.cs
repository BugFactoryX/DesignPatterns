namespace Factory.Notification.Factory;

internal class EmailNotificationCreator : NotificationCreator
{
  protected override INotification CreateNotification()
  {
    return new EmailNotification();
  }
}
