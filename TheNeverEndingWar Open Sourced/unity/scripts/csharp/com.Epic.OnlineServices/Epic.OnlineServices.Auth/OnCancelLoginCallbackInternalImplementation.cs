using Cpp2ILInjected;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007E3")]
internal static class OnCancelLoginCallbackInternalImplementation
{
	[Token(Token = "0x400160F")]
	private static OnCancelLoginCallbackInternal s_Delegate;

	[Token(Token = "0x17000825")]
	public static OnCancelLoginCallbackInternal Delegate
	{
		[Token(Token = "0x60020D4")]
		[Address(RVA = "0x1BC2DF0", Offset = "0x1BBEDF0", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnCancelLoginCallbackInternal))]
	[Token(Token = "0x60020D5")]
	[Address(RVA = "0x1BC53D8", Offset = "0x1BC13D8", Length = "0xAC")]
	public static void EntryPoint(ref CancelLoginCallbackInfoInternal data)
	{
	}
}
