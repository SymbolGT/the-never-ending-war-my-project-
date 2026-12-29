using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200036E")]
internal static class OnDeleteFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E4")]
	private static OnDeleteFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036A")]
	public static OnDeleteFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FB1")]
		[Address(RVA = "0x1B7BFA4", Offset = "0x1B77FA4", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnDeleteFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FB2")]
	[Address(RVA = "0x1B7BEF0", Offset = "0x1B77EF0", Length = "0xB4")]
	public static void EntryPoint(ref DeleteFileCallbackInfoInternal data)
	{
	}
}
