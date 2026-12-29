using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x2000091")]
public static class ApplicationLifecycle
{
	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x2F6D020", Offset = "0x2F69020", Length = "0x1D0")]
	public static void SetLaunchIntentChangedNotificationCallback(Message<string>.Callback callback)
	{
	}

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x2F6D1F0", Offset = "0x2F691F0", Length = "0x21C")]
	public static Request<LaunchDetails> GetLaunchDetailsRequest()
	{
		return null;
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x2F6D40C", Offset = "0x2F6940C", Length = "0x2A8")]
	public static Request LogDeeplinkResultRequest(string trackingId, LaunchResult result)
	{
		return null;
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x2F6D6B4", Offset = "0x2F696B4", Length = "0xA0")]
	public static LaunchDetails GetLaunchDetails()
	{
		return null;
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x2F6D754", Offset = "0x2F69754", Length = "0xA4")]
	public static void LogDeeplinkResult(string trackingId, LaunchResult result)
	{
	}
}
