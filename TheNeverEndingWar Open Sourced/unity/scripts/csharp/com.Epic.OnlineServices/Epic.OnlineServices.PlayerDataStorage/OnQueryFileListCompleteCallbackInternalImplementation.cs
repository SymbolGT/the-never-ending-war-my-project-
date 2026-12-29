using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200037A")]
internal static class OnQueryFileListCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E8")]
	private static OnQueryFileListCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036E")]
	public static OnQueryFileListCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FD9")]
		[Address(RVA = "0x1B7D1BC", Offset = "0x1B791BC", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
	[Token(Token = "0x6000FDA")]
	[Address(RVA = "0x1B7D10C", Offset = "0x1B7910C", Length = "0xB0")]
	public static void EntryPoint(ref QueryFileListCallbackInfoInternal data)
	{
	}
}
