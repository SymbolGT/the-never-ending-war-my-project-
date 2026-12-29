using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200008E")]
internal static class OnShowNativeProfileCallbackInternalImplementation
{
	[Token(Token = "0x40002C9")]
	private static OnShowNativeProfileCallbackInternal s_Delegate;

	[Token(Token = "0x1700006B")]
	public static OnShowNativeProfileCallbackInternal Delegate
	{
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0x1B4CF88", Offset = "0x1B48F88", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowNativeProfileCallbackInternal))]
	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1B4CED8", Offset = "0x1B48ED8", Length = "0xB0")]
	public static void EntryPoint(ref ShowNativeProfileCallbackInfoInternal data)
	{
	}
}
