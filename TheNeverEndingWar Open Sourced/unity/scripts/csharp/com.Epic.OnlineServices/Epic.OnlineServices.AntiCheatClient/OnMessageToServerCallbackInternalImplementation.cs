using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000777")]
internal static class OnMessageToServerCallbackInternalImplementation
{
	[Token(Token = "0x400147D")]
	private static OnMessageToServerCallbackInternal s_Delegate;

	[Token(Token = "0x17000795")]
	public static OnMessageToServerCallbackInternal Delegate
	{
		[Token(Token = "0x6001EF2")]
		[Address(RVA = "0x1BBBFB0", Offset = "0x1BB7FB0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToServerCallbackInternal))]
	[Token(Token = "0x6001EF3")]
	[Address(RVA = "0x1BBE4AC", Offset = "0x1BBA4AC", Length = "0xB4")]
	public static void EntryPoint(ref OnMessageToServerCallbackInfoInternal data)
	{
	}
}
