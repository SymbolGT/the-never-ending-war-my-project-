using Cpp2ILInjected;

namespace Oculus.Platform;

[Token(Token = "0x20000CE")]
public static class Notifications
{
	[Token(Token = "0x60002DA")]
	[Address(RVA = "0x2F852C4", Offset = "0x2F812C4", Length = "0x354")]
	public static Request TriggerNotification(ulong request_id, ulong[] userIDs)
	{
		return null;
	}

	[Token(Token = "0x60002DB")]
	[Address(RVA = "0x2F85618", Offset = "0x2F81618", Length = "0x24C")]
	public static Request DeviceNotification(DeviceNotificationConfig deviceNotificationConfig)
	{
		return null;
	}
}
