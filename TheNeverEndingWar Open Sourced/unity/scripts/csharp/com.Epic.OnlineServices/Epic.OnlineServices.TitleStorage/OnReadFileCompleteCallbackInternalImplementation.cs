using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000CB")]
internal static class OnReadFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x400036A")]
	private static OnReadFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AF")]
	public static OnReadFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x1B51390", Offset = "0x1B4D390", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
	[Token(Token = "0x60005BA")]
	[Address(RVA = "0x1B512E0", Offset = "0x1B4D2E0", Length = "0xB0")]
	public static void EntryPoint(ref ReadFileCallbackInfoInternal data)
	{
	}
}
