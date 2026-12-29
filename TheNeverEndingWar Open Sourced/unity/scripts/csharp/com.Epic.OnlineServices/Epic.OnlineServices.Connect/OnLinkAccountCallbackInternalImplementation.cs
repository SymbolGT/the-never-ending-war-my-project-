using Cpp2ILInjected;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006C1")]
internal static class OnLinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x400123B")]
	private static OnLinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x170006DB")]
	public static OnLinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x6001C52")]
		[Address(RVA = "0x1BB3C80", Offset = "0x1BAFC80", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	[Token(Token = "0x6001C53")]
	[Address(RVA = "0x1BB3BCC", Offset = "0x1BAFBCC", Length = "0xB4")]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data)
	{
	}
}
