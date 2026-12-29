using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000C0")]
public static class Livestreaming
{
	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x2F7F078", Offset = "0x2F7B078", Length = "0x260")]
	public static Request<LivestreamingApplicationStatus> IsAllowedForApplication(string packageName)
	{
		return null;
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x2F7F2D8", Offset = "0x2F7B2D8", Length = "0x21C")]
	public static Request<LivestreamingStartResult> StartPartyStream()
	{
		return null;
	}

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x2F7F4F4", Offset = "0x2F7B4F4", Length = "0x2E4")]
	public static Request<LivestreamingStartResult> StartStream(LivestreamingAudience audience, LivestreamingMicrophoneStatus micStatus)
	{
		return null;
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x2F7F7D8", Offset = "0x2F7B7D8", Length = "0x208")]
	public static Request StopPartyStream()
	{
		return null;
	}

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x2F7F9E0", Offset = "0x2F7B9E0", Length = "0x21C")]
	public static Request<LivestreamingVideoStats> StopStream()
	{
		return null;
	}

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x2F7FBFC", Offset = "0x2F7BBFC", Length = "0x274")]
	public static Request UpdateMicStatus(LivestreamingMicrophoneStatus micStatus)
	{
		return null;
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x2F7FE70", Offset = "0x2F7BE70", Length = "0x1D0")]
	public static void SetStatusChangeNotificationCallback(Message<LivestreamingStatus>.Callback callback)
	{
	}
}
