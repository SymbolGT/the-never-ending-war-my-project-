using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000383")]
internal static class OnWriteFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009EB")]
	private static OnWriteFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000371")]
	public static OnWriteFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FF7")]
		[Address(RVA = "0x1B7DF6C", Offset = "0x1B79F6C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnWriteFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x1B7DEBC", Offset = "0x1B79EBC", Length = "0xB0")]
	public static void EntryPoint(ref WriteFileCallbackInfoInternal data)
	{
	}
}
