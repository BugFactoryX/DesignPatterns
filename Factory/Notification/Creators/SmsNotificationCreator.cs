namespace Factory.Notification.Factory;

internal class SmsNotificationCreator : NotificationCreator
{
  protected override INotification CreateNotification()
  {
    return new SmsNotification();
  }
}
