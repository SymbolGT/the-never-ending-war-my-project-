using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007EC")]
internal static class OnLoginCallbackInternalImplementation
{
	[Token(Token = "0x4001612")]
	private static OnLoginCallbackInternal s_Delegate;

	[Token(Token = "0x17000828")]
	public static OnLoginCallbackInternal Delegate
	{
		[Token(Token = "0x60020F2")]
		[Address(RVA = "0x1BC60B4", Offset = "0x1BC20B4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnLoginCallbackInternal))]
	[Token(Token = "0x60020F3")]
	[Address(RVA = "0x1BC5FFC", Offset = "0x1BC1FFC", Length = "0xB8")]
	public static void EntryPoint(ref LoginCallbackInfoInternal data)
	{
	}
}
