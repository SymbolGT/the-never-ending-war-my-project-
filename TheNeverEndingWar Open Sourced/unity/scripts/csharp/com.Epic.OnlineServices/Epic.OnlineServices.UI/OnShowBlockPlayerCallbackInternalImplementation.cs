using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000086")]
internal static class OnShowBlockPlayerCallbackInternalImplementation
{
	[Token(Token = "0x40002BF")]
	private static OnShowBlockPlayerCallbackInternal s_Delegate;

	[Token(Token = "0x17000064")]
	public static OnShowBlockPlayerCallbackInternal Delegate
	{
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x1B4C51C", Offset = "0x1B4851C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnShowBlockPlayerCallbackInternal))]
	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1B4C46C", Offset = "0x1B4846C", Length = "0xB0")]
	public static void EntryPoint(ref OnShowBlockPlayerCallbackInfoInternal data)
	{
	}
}
