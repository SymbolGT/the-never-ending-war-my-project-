using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x2000705")]
internal static class OnMessageToClientCallbackInternalImplementation
{
	[Token(Token = "0x40012B7")]
	private static OnMessageToClientCallbackInternal s_Delegate;

	[Token(Token = "0x17000715")]
	public static OnMessageToClientCallbackInternal Delegate
	{
		[Token(Token = "0x6001D5E")]
		[Address(RVA = "0x1BB7654", Offset = "0x1BB3654", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToClientCallbackInternal))]
	[Token(Token = "0x6001D5F")]
	[Address(RVA = "0x1BB9D14", Offset = "0x1BB5D14", Length = "0xB0")]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
	{
	}
}
