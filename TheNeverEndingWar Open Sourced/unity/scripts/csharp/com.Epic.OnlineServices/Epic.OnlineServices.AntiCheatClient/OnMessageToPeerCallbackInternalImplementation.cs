using Cpp2ILInjected;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000774")]
internal static class OnMessageToPeerCallbackInternalImplementation
{
	[Token(Token = "0x400147C")]
	private static OnMessageToPeerCallbackInternal s_Delegate;

	[Token(Token = "0x17000794")]
	public static OnMessageToPeerCallbackInternal Delegate
	{
		[Token(Token = "0x6001EE8")]
		[Address(RVA = "0x1BBBD74", Offset = "0x1BB7D74", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnMessageToPeerCallbackInternal))]
	[Token(Token = "0x6001EE9")]
	[Address(RVA = "0x1BBE0DC", Offset = "0x1BBA0DC", Length = "0xB0")]
	public static void EntryPoint(ref OnMessageToClientCallbackInfoInternal data)
	{
	}
}
