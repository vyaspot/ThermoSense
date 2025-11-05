using ThermoSense.Enums;

namespace ThermoSense.Notifications;

public record StatusLog(string Message);

public record StatusRecord(int Total = 0, int Showing = 0);

public record ContentWidowSize(double Width = 0, double Height = 0);

public record ItemSavedMessage(bool IsNew = true);

public record ItemSelectedMessage<T>(T? Item, string Msg = "");

public record ItemUpdatedMessage();

public record ShowControl(bool Show, ControlView ControlName, int ViewArea = 1);
