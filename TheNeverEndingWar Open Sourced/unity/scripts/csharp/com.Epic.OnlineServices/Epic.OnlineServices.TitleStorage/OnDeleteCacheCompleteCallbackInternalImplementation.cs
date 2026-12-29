using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000BF")]
internal static class OnDeleteCacheCompleteCallbackInternalImplementation
{
	[Token(Token = "0x4000366")]
	private static OnDeleteCacheCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x170000AB")]
	public static OnDeleteCacheCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x1B5017C", Offset = "0x1B4C17C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1B500C8", Offset = "0x1B4C0C8", Length = "0xB4")]
	public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data)
	{
	}
}
