using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000162")]
internal static class OnUnregisterPlayersCallbackInternalImplementation
{
	[Token(Token = "0x400048E")]
	private static OnUnregisterPlayersCallbackInternal s_Delegate;

	[Token(Token = "0x17000132")]
	public static OnUnregisterPlayersCallbackInternal Delegate
	{
		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x1B5A610", Offset = "0x1B56610", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnUnregisterPlayersCallbackInternal))]
	[Token(Token = "0x60007CC")]
	[Address(RVA = "0x1B5A55C", Offset = "0x1B5655C", Length = "0xB4")]
	public static void EntryPoint(ref UnregisterPlayersCallbackInfoInternal data)
	{
	}
}
