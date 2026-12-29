using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E9")]
internal static class OnLinkAccountCallbackInternalImplementation
{
	[Token(Token = "0x4001611")]
	private static OnLinkAccountCallbackInternal s_Delegate;

	[Token(Token = "0x17000827")]
	public static OnLinkAccountCallbackInternal Delegate
	{
		[Token(Token = "0x60020E8")]
		[Address(RVA = "0x1BC5C24", Offset = "0x1BC1C24", Length = "0xB8")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLinkAccountCallbackInternal))]
	[Token(Token = "0x60020E9")]
	[Address(RVA = "0x1BC5B70", Offset = "0x1BC1B70", Length = "0xB4")]
	public static void EntryPoint(ref LinkAccountCallbackInfoInternal data)
	{
	}
}
