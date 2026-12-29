using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000702")]
internal static class OnClientAuthStatusChangedCallbackInternalImplementation
{
	[Token(Token = "0x40012B6")]
	private static OnClientAuthStatusChangedCallbackInternal s_Delegate;

	[Token(Token = "0x17000714")]
	public static OnClientAuthStatusChangedCallbackInternal Delegate
	{
		[Token(Token = "0x6001D54")]
		[Address(RVA = "0x1BB7418", Offset = "0x1BB3418", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnClientAuthStatusChangedCallbackInternal))]
	[Token(Token = "0x6001D55")]
	[Address(RVA = "0x1BB9940", Offset = "0x1BB5940", Length = "0xB4")]
	public static void EntryPoint(ref OnClientAuthStatusChangedCallbackInfoInternal data)
	{
	}
}
