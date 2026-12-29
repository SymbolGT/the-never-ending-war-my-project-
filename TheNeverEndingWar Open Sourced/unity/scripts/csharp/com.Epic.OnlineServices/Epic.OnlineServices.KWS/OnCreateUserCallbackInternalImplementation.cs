using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x2000526")]
internal static class OnCreateUserCallbackInternalImplementation
{
	[Token(Token = "0x4000E28")]
	private static OnCreateUserCallbackInternal s_Delegate;

	[Token(Token = "0x1700051E")]
	public static OnCreateUserCallbackInternal Delegate
	{
		[Token(Token = "0x600161D")]
		[Address(RVA = "0x1B98934", Offset = "0x1B94934", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCreateUserCallbackInternal))]
	[Token(Token = "0x600161E")]
	[Address(RVA = "0x1B99594", Offset = "0x1B95594", Length = "0xB0")]
	public static void EntryPoint(ref CreateUserCallbackInfoInternal data)
	{
	}
}
