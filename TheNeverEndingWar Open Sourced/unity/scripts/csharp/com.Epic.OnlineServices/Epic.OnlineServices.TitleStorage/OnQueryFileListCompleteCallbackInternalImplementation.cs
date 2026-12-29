using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000C8")]
internal static class OnQueryFileListCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000369")]
	private static OnQueryFileListCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AE")]
	public static OnQueryFileListCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x1B50F0C", Offset = "0x1B4CF0C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
	[Token(Token = "0x60005B0")]
	[Address(RVA = "0x1B50E5C", Offset = "0x1B4CE5C", Length = "0xB0")]
	public static void EntryPoint(ref QueryFileListCallbackInfoInternal data)
	{
	}
}
