using ThermoSense.Notifications;

namespace ThermoSense.Services.Notifications;

public static class NotificationService
{
    public static void Notify(string message) =>
        Messenger.Instance.Publish(new StatusLog(message));
}
