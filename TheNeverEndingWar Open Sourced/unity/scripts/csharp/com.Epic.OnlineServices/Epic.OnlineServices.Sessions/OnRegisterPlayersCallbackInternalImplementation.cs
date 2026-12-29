using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200014A")]
internal static class OnRegisterPlayersCallbackInternalImplementation
{
	[Token(Token = "0x4000486")]
	private static OnRegisterPlayersCallbackInternal s_Delegate;

	[Token(Token = "0x1700012A")]
	public static OnRegisterPlayersCallbackInternal Delegate
	{
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x1B581F4", Offset = "0x1B541F4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnRegisterPlayersCallbackInternal))]
	[Token(Token = "0x600077C")]
	[Address(RVA = "0x1B58144", Offset = "0x1B54144", Length = "0xB0")]
	public static void EntryPoint(ref RegisterPlayersCallbackInfoInternal data)
	{
	}
}
