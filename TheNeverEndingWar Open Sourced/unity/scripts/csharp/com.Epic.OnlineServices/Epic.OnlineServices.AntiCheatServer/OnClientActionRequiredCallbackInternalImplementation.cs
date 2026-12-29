using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer;

[Token(Token = "0x20006FF")]
internal static class OnClientActionRequiredCallbackInternalImplementation
{
	[Token(Token = "0x40012B5")]
	private static OnClientActionRequiredCallbackInternal s_Delegate;

	[Token(Token = "0x17000713")]
	public static OnClientActionRequiredCallbackInternal Delegate
	{
		[Token(Token = "0x6001D4A")]
		[Address(RVA = "0x1BB71DC", Offset = "0x1BB31DC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnClientActionRequiredCallbackInternal))]
	[Token(Token = "0x6001D4B")]
	[Address(RVA = "0x1BB9570", Offset = "0x1BB5570", Length = "0xB0")]
	public static void EntryPoint(ref OnClientActionRequiredCallbackInfoInternal data)
	{
	}
}
