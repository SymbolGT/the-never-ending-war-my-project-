using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000D3")]
public static class PushNotification
{
	[Token(Token = "0x60002FD")]
	[Address(RVA = "0x2F875A4", Offset = "0x2F835A4", Length = "0x218")]
	public static Request<PushNotificationResult> Register()
	{
		return null;
	}

	[Token(Token = "0x60002FE")]
	[Address(RVA = "0x2F878E8", Offset = "0x2F838E8", Length = "0x25C")]
	public static Request<PushNotificationResult> RegisterWithFamilyDeviceId(string familyDeviceId)
	{
		return null;
	}

	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x2F87B44", Offset = "0x2F83B44", Length = "0x218")]
	public static Request<bool> Unregister()
	{
		return null;
	}
}
