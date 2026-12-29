using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x200037D")]
internal static class OnReadFileCompleteCallbackInternalImplementation
{
	[Token(Token = "0x40009E9")]
	private static OnReadFileCompleteCallbackInternal s_Delegate;

	[Token(Token = "0x1700036F")]
	public static OnReadFileCompleteCallbackInternal Delegate
	{
		[Token(Token = "0x6000FE3")]
		[Address(RVA = "0x1B7D640", Offset = "0x1B79640", Length = "0xB4")]
		get
		{
			return null;
		}
	}

	[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
	[Token(Token = "0x6000FE4")]
	[Address(RVA = "0x1B7D590", Offset = "0x1B79590", Length = "0xB0")]
	public static void EntryPoint(ref ReadFileCallbackInfoInternal data)
	{
	}
}
