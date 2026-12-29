using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200036B")]
internal static class OnDeleteCacheCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E3")]
	private static OnDeleteCacheCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x17000369")]
	public static OnDeleteCacheCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FA7")]
		[Address(RVA = "0x1B7BB1C", Offset = "0x1B77B1C", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
	[Token(Token = "0x6000FA8")]
	[Address(RVA = "0x1B7BA68", Offset = "0x1B77A68", Length = "0xB4")]
	public static void EntryPoint(ref DeleteCacheCallbackInfoInternal data)
	{
	}
}
