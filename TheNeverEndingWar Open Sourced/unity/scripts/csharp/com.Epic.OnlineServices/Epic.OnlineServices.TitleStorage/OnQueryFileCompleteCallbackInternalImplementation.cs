using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C5")]
internal static class OnQueryFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000368")]
	private static OnQueryFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AD")]
	public static OnQueryFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x1B50A88", Offset = "0x1B4CA88", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x1B509D4", Offset = "0x1B4C9D4", Length = "0xB4")]
	public static void EntryPoint(ref QueryFileCallbackInfoInternal data)
	{
	}
}
