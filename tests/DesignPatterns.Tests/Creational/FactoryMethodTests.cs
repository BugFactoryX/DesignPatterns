namespace DesignPatterns.Tests.Creational;

public sealed class FactoryMethodTests
{
    [Fact]
    public void EmailSenderChoosesEmailDelivery()
    {
        NotificationSender sender = new EmailSender();

        var delivery = sender.Send("Ready");

        Assert.Equal("Email delivered: Ready", delivery);
    }

    [Fact]
    public void SmsSenderChoosesSmsDelivery()
    {
        NotificationSender sender = new SmsSender();

        var delivery = sender.Send("Ready");

        Assert.Equal("SMS delivered: Ready", delivery);
    }

    [Fact]
    public void SharedWorkflowRejectsAnEmptyMessage()
    {
        NotificationSender sender = new SmsSender();

        Assert.Throws<ArgumentException>(() => sender.Send(" "));
    }
}
