using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000080")]
internal static class OnScreenKeyboardRequestedCallbackInternalImplementation
{
	[Token(Token = "0x40002B0")]
	private static OnScreenKeyboardRequestedCallbackInternal s_Delegate;

	[Token(Token = "0x17000060")]
	public static OnScreenKeyboardRequestedCallbackInternal Delegate
	{
		[Token(Token = "0x6000489")]
		[Address(RVA = "0x1B4BFD4", Offset = "0x1B47FD4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnScreenKeyboardRequestedCallbackInternal))]
	[Token(Token = "0x600048A")]
	[Address(RVA = "0x1B4BF28", Offset = "0x1B47F28", Length = "0xAC")]
	public static void EntryPoint(ref OnScreenKeyboardRequestedCallbackInfoInternal data)
	{
	}
}
